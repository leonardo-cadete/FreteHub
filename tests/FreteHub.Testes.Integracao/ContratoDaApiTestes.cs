using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FreteHub.Testes.Integracao;

public class ContratoDaApiTestes(WebApplicationFactory<Program> api) : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task Swagger_descreve_os_endpoints_da_versao_1()
    {
        var documento = await api.CreateClient().GetFromJsonAsync<JsonElement>(
            "/swagger/v1/swagger.json", TestContext.Current.CancellationToken);

        Assert.True(documento.GetProperty("paths").TryGetProperty("/auth/token", out _));
    }

    [Fact]
    public async Task Versao_desconhecida_devolve_400()
    {
        var resposta = await api.CreateClient().PostAsJsonAsync(
            "/auth/token?api-version=9",
            new { login = "operador", senha = "fretehub" },
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
    }

    [Fact]
    public async Task Rota_inexistente_devolve_404_em_problem_details()
    {
        var resposta = await api.CreateClient().GetAsync("/nao-existe", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, resposta.StatusCode);
        Assert.Equal("application/problem+json", resposta.Content.Headers.ContentType?.MediaType);
    }
}
