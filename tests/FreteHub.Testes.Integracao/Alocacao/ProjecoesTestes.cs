using FreteHub.Alocacao.Domain;
using FreteHub.Contracts.Eventos.Cargas;
using FreteHub.Contracts.Eventos.Frota;
using FreteHub.Testes.Integracao.Infra;
using Microsoft.EntityFrameworkCore;

namespace FreteHub.Testes.Integracao.Alocacao;

public class ProjecoesTestes(FreteHubApi api)
{
    [Fact]
    public async Task Eventos_do_veiculo_invertidos_e_repetidos_deixam_o_estado_mais_novo()
    {
        var cadastrado = new RetratoDoVeiculo(Guid.NewGuid(), 1, TipoDeVeiculo.Sider, 10_000, 50, -23.55, -46.63, Ativo: true);
        var alterado = cadastrado with { Versao = 2, CapacidadePesoKg = 8_000 };
        var inativado = alterado with { Versao = 3, Ativo = false };

        await api.EntregarAsync(new VeiculoAlterado(alterado));
        await api.EntregarAsync(new VeiculoCadastrado(cadastrado));
        await api.EntregarAsync(new VeiculoInativado(inativado));
        await api.EntregarAsync(new VeiculoAlterado(alterado));

        var veiculo = await api.LerDaAlocacaoAsync(alocacao =>
            alocacao.Veiculos.SingleAsync(v => v.Id == cadastrado.VeiculoId, TestContext.Current.CancellationToken));
        Assert.Equal((3, false), (veiculo.Versao, veiculo.Ativo));
        Assert.Equal(new Medida(8_000, 50), veiculo.Capacidade);
    }

    [Fact]
    public async Task Publicacao_repetida_registra_a_carga_uma_vez()
    {
        var retrato = new RetratoDaCarga(Guid.NewGuid(), TipoDeCarga.Granel, 1_000, 5.25m, -12.54, -55.72);

        await api.EntregarAsync(new CargaPublicada(retrato));
        await api.EntregarAsync(new CargaPublicada(retrato));

        var carga = await api.LerDaAlocacaoAsync(alocacao =>
            alocacao.Cargas.SingleAsync(c => c.Id == retrato.CargaId, TestContext.Current.CancellationToken));
        Assert.Equal(TipoDeCarga.Granel, carga.Tipo);
        Assert.Equal(new Medida(1_000, 5.25m), carga.Medida);
        Assert.Equal(new Coordenada(-12.54, -55.72), carga.Origem);
        Assert.False(carga.Encerrada);
    }

    [Theory]
    [InlineData(nameof(CargaCancelada))]
    [InlineData(nameof(CargaEntregue))]
    public async Task Fim_da_carga_que_chega_antes_da_publicacao_prevalece(string fim)
    {
        var retrato = new RetratoDaCarga(Guid.NewGuid(), TipoDeCarga.Seca, 1_000, 5, -12.54, -55.72);

        await api.EntregarAsync(fim == nameof(CargaCancelada) ? new CargaCancelada(retrato) : new CargaEntregue(retrato));
        await api.EntregarAsync(new CargaPublicada(retrato));

        Assert.True(await api.LerDaAlocacaoAsync(alocacao =>
            alocacao.Cargas.AnyAsync(c => c.Id == retrato.CargaId && c.Encerrada, TestContext.Current.CancellationToken)));
    }
}
