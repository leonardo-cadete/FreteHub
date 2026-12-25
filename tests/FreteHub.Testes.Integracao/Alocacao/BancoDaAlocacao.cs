using FreteHub.Alocacao.Infra;
using FreteHub.Testes.Integracao.Infra;
using Microsoft.Extensions.DependencyInjection;

namespace FreteHub.Testes.Integracao.Alocacao;

public static class BancoDaAlocacao
{
    public static async Task<T> LerDaAlocacaoAsync<T>(this FreteHubApi api, Func<AlocacaoDbContext, Task<T>> consulta)
    {
        await using var escopo = api.Services.CreateAsyncScope();

        return await consulta(escopo.ServiceProvider.GetRequiredService<AlocacaoDbContext>());
    }
}
