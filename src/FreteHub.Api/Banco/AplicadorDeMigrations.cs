using Microsoft.EntityFrameworkCore;

namespace FreteHub.Api.Banco;

/// <summary>
/// Atualiza o schema de um contexto antes de a API aceitar requisições.
/// O EF Core usa um bloqueio no banco, então várias instâncias podem subir ao mesmo tempo.
/// </summary>
public sealed class AplicadorDeMigrations<TContext>(IServiceScopeFactory escopos) : IHostedService
    where TContext : DbContext
{
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await using var escopo = escopos.CreateAsyncScope();

        await escopo.ServiceProvider.GetRequiredService<TContext>().Database.MigrateAsync(cancellationToken);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
