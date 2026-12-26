using FreteHub.Alocacao;
using FreteHub.Alocacao.Infra;
using FreteHub.Api.Banco;
using FreteHub.Testes.Integracao.Infra;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FreteHub.Testes.Integracao;

public class MigrationsSimultaneasTestes(FreteHubApi api)
{
    [Fact]
    public async Task Varias_instancias_podem_subir_juntas_em_um_banco_vazio()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        await using var instancia = await api.CriarBancoIsoladoAsync("vazio", servicos => servicos.AddAlocacao());
        var escopos = instancia.GetRequiredService<IServiceScopeFactory>();

        await Task.WhenAll(Enumerable.Range(0, 5).Select(_ =>
            new AplicadorDeMigrations<AlocacaoDbContext>(escopos).StartAsync(cancellationToken)));

        await using var escopo = instancia.CreateAsyncScope();
        Assert.Empty(await escopo.ServiceProvider.GetRequiredService<AlocacaoDbContext>().Database.GetPendingMigrationsAsync(cancellationToken));
    }
}
