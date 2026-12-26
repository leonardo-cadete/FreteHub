using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using FreteHub.Testes.Integracao.Infra;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Testcontainers.PostgreSql;

[assembly: AssemblyFixture(typeof(FreteHubApi))]

namespace FreteHub.Testes.Integracao.Infra;

/// <summary>A API real sobre um Postgres real, compartilhada por todos os testes do projeto.</summary>
public sealed class FreteHubApi : WebApplicationFactory<Program>, IAsyncLifetime
{
    // Os testes de disputa rodam em paralelo e, juntos, passam das 100 conexões que o Postgres aceita por padrão.
    private readonly PostgreSqlContainer _banco = new PostgreSqlBuilder("postgres:17-alpine")
        .WithCommand("-c", "max_connections=300")
        .Build();

    public async ValueTask InitializeAsync()
    {
        await _banco.StartAsync();

        // Sobe a API já aqui. A subida sob demanda não é segura entre threads: as classes de teste,
        // que rodam em paralelo, criariam várias instâncias da API ao mesmo tempo.
        StartServer();
    }

    public override async ValueTask DisposeAsync()
    {
        await base.DisposeAsync();
        await _banco.DisposeAsync();
    }

    /// <summary>Cliente HTTP já autenticado como um dos usuários de desenvolvimento.</summary>
    public async Task<HttpClient> EntrarComoAsync(string login)
    {
        var cliente = CreateClient();
        var resposta = await cliente.PostAsJsonAsync("/auth/token", new { login, senha = "fretehub" });
        var token = await resposta.EnsureSuccessStatusCode().Content.ReadFromJsonAsync<JsonElement>();

        cliente.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token.GetProperty("accessToken").GetString());

        return cliente;
    }

    // Sem o seed: os 5.000 veículos ocupariam os despachantes, e os testes esperariam por eles.
    protected override void ConfigureWebHost(IWebHostBuilder host) => host
        .UseSetting("ConnectionStrings:FreteHub", _banco.GetConnectionString())
        .UseSetting("Seed", "false")
        .UseSetting("Serilog:MinimumLevel:Default", "Error");
}
