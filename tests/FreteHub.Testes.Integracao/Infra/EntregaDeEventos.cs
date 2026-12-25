using FreteHub.Contracts.Eventos;
using Mediator;
using Microsoft.Extensions.DependencyInjection;

namespace FreteHub.Testes.Integracao.Infra;

public static class EntregaDeEventos
{
    /// <summary>Entrega um evento direto aos consumidores, sem outbox, na ordem que o teste quiser.</summary>
    public static async Task EntregarAsync(this FreteHubApi api, IEventoDeIntegracao evento)
    {
        await using var escopo = api.Services.CreateAsyncScope();

        await escopo.ServiceProvider.GetRequiredService<IPublisher>().Publish((object)evento, TestContext.Current.CancellationToken);
    }
}
