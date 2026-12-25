using Microsoft.EntityFrameworkCore;

namespace FreteHub.Api.Banco;

/// <summary>
/// Atualiza o schema de um contexto antes de a API aceitar requisições.
/// Se várias instâncias subirem juntas, uma atualiza e as outras esperam. O bloqueio do próprio EF não basta:
/// ele é solto entre uma migration e a seguinte.
/// </summary>
public sealed class AplicadorDeMigrations<TContext>(IServiceScopeFactory escopos) : IHostedService
    where TContext : DbContext
{
    // Só precisa ser o mesmo número em todas as instâncias.
    private const long Trava = 20_261_228;

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await using var escopo = escopos.CreateAsyncScope();
        var banco = escopo.ServiceProvider.GetRequiredService<TContext>().Database;

        // A trava pertence à conexão, que por isso fica aberta até o fim.
        await banco.OpenConnectionAsync(cancellationToken);
        await banco.ExecuteSqlAsync($"SELECT pg_advisory_lock({Trava})", cancellationToken);
        try
        {
            await banco.MigrateAsync(cancellationToken);
        }
        finally
        {
            await banco.ExecuteSqlAsync($"SELECT pg_advisory_unlock({Trava})", CancellationToken.None);
        }
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
