using FreteHub.Alocacao.Domain;
using FreteHub.Alocacao.Features.CancelarAlocacao;
using FreteHub.Contracts.Comum.Erros;
using FreteHub.Contracts.Eventos.Alocacao;
using static FreteHub.Testes.Unidade.Alocacao.Exemplos;
using Reserva = FreteHub.Alocacao.Domain.Alocacao;

namespace FreteHub.Testes.Unidade.Alocacao;

public class CancelarAlocacaoHandlerTestes
{
    private readonly Veiculo _veiculo = Veiculo();
    private readonly Reserva _alocacao;
    private readonly RepositorioDeAlocacoesEmMemoria _repositorio;

    public CancelarAlocacaoHandlerTestes()
    {
        var carga = Carga();
        _alocacao = Reserva.Reservar(carga, _veiculo, Agora);
        _repositorio = new() { Cargas = [carga], Veiculos = [_veiculo], Alocacoes = [_alocacao] };
    }

    [Fact]
    public async Task Repetir_devolve_o_mesmo_estado_e_libera_e_anuncia_uma_so_vez()
    {
        var primeira = await CancelarAsync(_alocacao.Id);
        var segunda = await CancelarAsync(_alocacao.Id);

        Assert.Equal(new CancelarAlocacaoResponse(_alocacao.Id, StatusDaAlocacao.Cancelada), primeira);
        Assert.Equal(primeira, segunda);
        Assert.Equal(Medida.Zero, _veiculo.Reservado);
        Assert.Equal(new AlocacaoCancelada(_alocacao.Id, _alocacao.CargaId, Numero: 1), Assert.Single(_repositorio.Eventos));
    }

    [Fact]
    public async Task Alocacao_desconhecida_nao_e_encontrada() =>
        await Assert.ThrowsAsync<RecursoNaoEncontradoException>(() => CancelarAsync(Guid.NewGuid()));

    private Task<CancelarAlocacaoResponse> CancelarAsync(Guid id) =>
        new CancelarAlocacaoHandler(_repositorio, new RelogioParado(Agora))
            .Handle(new CancelarAlocacaoCommand(id), TestContext.Current.CancellationToken).AsTask();
}
