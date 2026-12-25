using FreteHub.Alocacao;
using FreteHub.Alocacao.Infra;
using FreteHub.Api.Banco;
using FreteHub.Testes.Integracao.Infra;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace FreteHub.Testes.Integracao;

public class MigrationsSimultaneasTestes(FreteHubApi api)
{
    [Fact]
    public async Task Varias_instancias_podem_subir_juntas_em_um_banco_vazio()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var original = api.Services.GetRequiredService<IConfiguration>().GetConnectionString("FreteHub");
        await using (var conexao = new NpgsqlConnection(original))
        {
            await conexao.OpenAsync(cancellationToken);
            await new NpgsqlCommand("CREATE DATABASE vazio", conexao).ExecuteNonQueryAsync(cancellationToken);
        }

        var bancoVazio = new NpgsqlConnectionStringBuilder(original) { Database = "vazio" }.ConnectionString;
        await using var instancia = new ServiceCollection()
            .AddSingleton<IConfiguration>(new ConfigurationBuilder()
                .AddInMemoryCollection([new("ConnectionStrings:FreteHub", bancoVazio)])
                .Build())
            .AddAlocacao()
            .BuildServiceProvider();
        var escopos = instancia.GetRequiredService<IServiceScopeFactory>();

        await Task.WhenAll(Enumerable.Range(0, 5).Select(_ =>
            new AplicadorDeMigrations<AlocacaoDbContext>(escopos).StartAsync(cancellationToken)));

        await using var escopo = instancia.CreateAsyncScope();
        Assert.Empty(await escopo.ServiceProvider.GetRequiredService<AlocacaoDbContext>().Database.GetPendingMigrationsAsync(cancellationToken));
    }
}
