using FreteHub.Alocacao.Infra;
using FreteHub.Contracts.Eventos;
using FreteHub.Testes.Integracao.Infra;
using Mediator;
using Microsoft.Extensions.DependencyInjection;

namespace FreteHub.Testes.Integracao.Alocacao;

public static class BancoDaAlocacao
{
    /// <summary>Entrega um evento direto aos consumidores, na ordem que o teste quiser.</summary>
    public static async Task EntregarAsync(this FreteHubApi api, IEventoDeIntegracao evento)
    {
        await using var escopo = api.Services.CreateAsyncScope();

        await escopo.ServiceProvider.GetRequiredService<IPublisher>().Publish((object)evento, TestContext.Current.CancellationToken);
    }

    public static async Task<T> LerDaAlocacaoAsync<T>(this FreteHubApi api, Func<AlocacaoDbContext, Task<T>> consulta)
    {
        await using var escopo = api.Services.CreateAsyncScope();

        return await consulta(escopo.ServiceProvider.GetRequiredService<AlocacaoDbContext>());
    }
}
