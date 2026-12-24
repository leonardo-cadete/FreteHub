using FreteHub.Cargas.Domain;
using FreteHub.Cargas.Features.CancelarCarga;
using FreteHub.Cargas.Features.EntregarCarga;
using FreteHub.Contracts.Comum.Erros;
using FreteHub.Contracts.Eventos.Cargas;

namespace FreteHub.Testes.Unidade.Cargas;

public class EncerrarCargaHandlersTestes
{
    private static readonly Guid Embarcador = Guid.NewGuid();

    [Fact]
    public async Task Cancelar_duas_vezes_anuncia_uma_so()
    {
        var carga = CargaDeTeste.Em(StatusDaCarga.Alocada, Embarcador);
        var cargas = new RepositorioDeCargasEmMemoria(carga);

        await CancelarAsync(cargas, carga.Id, Embarcador);
        var segunda = await CancelarAsync(cargas, carga.Id, Embarcador);

        Assert.Equal(StatusDaCarga.Cancelada, segunda.Status);
        Assert.Equal(new CargaCancelada(carga.Retratar()), Assert.Single(cargas.Eventos));
    }

    [Fact]
    public async Task Entregar_duas_vezes_anuncia_uma_so()
    {
        var carga = CargaDeTeste.Em(StatusDaCarga.Alocada, Embarcador);
        var cargas = new RepositorioDeCargasEmMemoria(carga);

        await EntregarAsync(cargas, carga.Id, Embarcador);
        var segunda = await EntregarAsync(cargas, carga.Id, Embarcador);

        Assert.Equal(StatusDaCarga.Entregue, segunda.Status);
        Assert.Equal(new CargaEntregue(carga.Retratar()), Assert.Single(cargas.Eventos));
    }

    [Fact]
    public async Task Transicao_recusada_nao_anuncia_nada()
    {
        var carga = CargaDeTeste.Em(StatusDaCarga.Publicada, Embarcador);
        var cargas = new RepositorioDeCargasEmMemoria(carga);

        await Assert.ThrowsAsync<RegraDeNegocioException>(() => EntregarAsync(cargas, carga.Id, Embarcador));

        Assert.Empty(cargas.Eventos);
    }

    [Fact]
    public async Task Carga_de_outro_embarcador_nao_e_encontrada()
    {
        var carga = CargaDeTeste.Em(StatusDaCarga.Alocada, Embarcador);
        var cargas = new RepositorioDeCargasEmMemoria(carga);

        await Assert.ThrowsAsync<RecursoNaoEncontradoException>(() => CancelarAsync(cargas, carga.Id, Guid.NewGuid()));
        await Assert.ThrowsAsync<RecursoNaoEncontradoException>(() => EntregarAsync(cargas, carga.Id, Guid.NewGuid()));

        Assert.Equal(StatusDaCarga.Alocada, carga.Status);
    }

    private static Task<CancelarCargaResponse> CancelarAsync(IRepositorioDeCargas cargas, Guid id, Guid embarcadorId) =>
        new CancelarCargaHandler(cargas)
            .Handle(new CancelarCargaCommand(id, embarcadorId), TestContext.Current.CancellationToken).AsTask();

    private static Task<EntregarCargaResponse> EntregarAsync(IRepositorioDeCargas cargas, Guid id, Guid embarcadorId) =>
        new EntregarCargaHandler(cargas)
            .Handle(new EntregarCargaCommand(id, embarcadorId), TestContext.Current.CancellationToken).AsTask();
}
