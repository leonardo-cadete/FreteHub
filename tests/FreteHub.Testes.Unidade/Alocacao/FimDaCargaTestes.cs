using FreteHub.Alocacao.Domain;
using FreteHub.Alocacao.Features.AoCancelarCarga;
using FreteHub.Alocacao.Features.AoEntregarCarga;
using FreteHub.Contracts.Eventos.Cargas;
using Reserva = FreteHub.Alocacao.Domain.Alocacao;

namespace FreteHub.Testes.Unidade.Alocacao;

public class FimDaCargaTestes
{
    private readonly RetratoDaCarga _retrato = new(Guid.NewGuid(), TipoDeCarga.Seca, 1_000, 5, -12.54, -55.72);
    private readonly Veiculo _veiculo = Exemplos.Veiculo();

    [Theory]
    [InlineData(true, StatusDaAlocacao.Cancelada)]
    [InlineData(false, StatusDaAlocacao.Encerrada)]
    public async Task Libera_a_capacidade_uma_so_vez_mesmo_com_o_evento_repetido(bool cancelada, StatusDaAlocacao esperado)
    {
        var carga = Carga.De(_retrato);
        var alocacao = Reserva.Reservar(carga, _veiculo, Exemplos.Agora);
        var repositorio = new RepositorioDeAlocacoesEmMemoria { Cargas = [carga], Veiculos = [_veiculo], Alocacoes = [alocacao] };

        await ReceberAsync(repositorio, cancelada);
        await ReceberAsync(repositorio, cancelada);

        Assert.Equal(esperado, alocacao.Status);
        Assert.Equal(Medida.Zero, _veiculo.Reservado);
        Assert.True(carga.Encerrada);
        Assert.Empty(repositorio.Eventos);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Carga_que_ainda_nao_era_conhecida_ja_nasce_encerrada(bool cancelada)
    {
        var repositorio = new RepositorioDeAlocacoesEmMemoria();

        await ReceberAsync(repositorio, cancelada);

        Assert.True(Assert.Single(repositorio.Cargas).Encerrada);
    }

    private async Task ReceberAsync(RepositorioDeAlocacoesEmMemoria repositorio, bool cancelada)
    {
        var relogio = new RelogioParado(Exemplos.Agora);
        var cancellationToken = TestContext.Current.CancellationToken;

        if (cancelada)
        {
            await new AoCancelarCargaHandler(repositorio, relogio).Handle(new CargaCancelada(_retrato), cancellationToken);
        }
        else
        {
            await new AoEntregarCargaHandler(repositorio, relogio).Handle(new CargaEntregue(_retrato), cancellationToken);
        }
    }
}
