using FreteHub.Alocacao;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace FreteHub.Testes.Integracao.Infra;

public static class AlocacaoIsolada
{
    /// <summary>
    /// O módulo de Alocação sobre um banco vazio e só dele, no mesmo Postgres dos demais testes.
    /// Para o que depende de não haver mais nada no banco.
    /// </summary>
    public static async Task<ServiceProvider> CriarAlocacaoIsoladaAsync(this FreteHubApi api, string banco)
    {
        var configuracao = api.Services.GetRequiredService<IConfiguration>();
        var original = configuracao.GetConnectionString("FreteHub");

        await using var conexao = new NpgsqlConnection(original);
        await conexao.OpenAsync(TestContext.Current.CancellationToken);
        await new NpgsqlCommand($"CREATE DATABASE {banco}", conexao).ExecuteNonQueryAsync(TestContext.Current.CancellationToken);

        return new ServiceCollection()
            .AddSingleton<IConfiguration>(new ConfigurationBuilder()
                .AddConfiguration(configuracao)
                .AddInMemoryCollection([new("ConnectionStrings:FreteHub", new NpgsqlConnectionStringBuilder(original) { Database = banco }.ConnectionString)])
                .Build())
            .AddAlocacao()
            .BuildServiceProvider();
    }
}
