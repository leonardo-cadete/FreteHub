using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace FreteHub.Testes.Integracao.Infra;

public static class BancoIsolado
{
    /// <summary>
    /// Só os módulos pedidos, sobre um banco vazio, no mesmo Postgres dos demais testes.
    /// Para o que depende de não haver mais nada no banco.
    /// </summary>
    public static async Task<ServiceProvider> CriarBancoIsoladoAsync(
        this FreteHubApi api,
        string banco,
        Action<IServiceCollection> adicionarModulos,
        bool comSeed = false)
    {
        var configuracao = api.Services.GetRequiredService<IConfiguration>();
        var original = configuracao.GetConnectionString("FreteHub");

        await using var conexao = new NpgsqlConnection(original);
        await conexao.OpenAsync(TestContext.Current.CancellationToken);
        await new NpgsqlCommand($"CREATE DATABASE {banco}", conexao).ExecuteNonQueryAsync(TestContext.Current.CancellationToken);

        var servicos = new ServiceCollection()
            .AddSingleton(TimeProvider.System)
            .AddSingleton<IConfiguration>(new ConfigurationBuilder()
                .AddConfiguration(configuracao)
                .AddInMemoryCollection(
                [
                    new("ConnectionStrings:FreteHub", new NpgsqlConnectionStringBuilder(original) { Database = banco }.ConnectionString),
                    new("Seed", comSeed.ToString())
                ])
                .Build());
        adicionarModulos(servicos);

        return servicos.BuildServiceProvider();
    }
}
