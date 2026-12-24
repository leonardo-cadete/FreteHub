using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.IdentityModel.JsonWebTokens;

namespace FreteHub.Testes.Integracao;

public class EmitirTokenTestes(WebApplicationFactory<Program> api) : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task Token_identifica_papel_e_organizacao()
    {
        var resposta = await PedirTokenAsync(new { login = "embarcador1", senha = "fretehub" });

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
        var corpo = await LerAsync(resposta);
        var token = new JsonWebToken(corpo.GetProperty("accessToken").GetString());
        Assert.Equal("embarcador", token.GetClaim("papel").Value);
        Assert.Equal("e0000000-0000-0000-0000-000000000001", token.GetClaim("organizacao_id").Value);
    }

    [Theory]
    [InlineData("embarcador1", "errada")]
    [InlineData("ninguem", "fretehub")]
    public async Task Credencial_errada_devolve_401(string login, string senha)
    {
        var resposta = await PedirTokenAsync(new { login, senha });

        Assert.Equal(HttpStatusCode.Unauthorized, resposta.StatusCode);
        Assert.Equal("application/problem+json", resposta.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Campo_ausente_devolve_400_apontando_o_campo()
    {
        var resposta = await PedirTokenAsync(new { login = "embarcador1" });

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
        var erros = (await LerAsync(resposta)).GetProperty("errors");
        Assert.True(erros.TryGetProperty("senha", out _), erros.ToString());
    }

    [Fact]
    public async Task Corpo_ilegivel_devolve_400_em_problem_details()
    {
        var resposta = await api.CreateClient().PostAsync(
            "/auth/token",
            new StringContent("{ isto não é json", System.Text.Encoding.UTF8, "application/json"),
            TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.BadRequest, resposta.StatusCode);
        Assert.Equal("application/problem+json", resposta.Content.Headers.ContentType?.MediaType);
    }

    private Task<HttpResponseMessage> PedirTokenAsync(object corpo) =>
        api.CreateClient().PostAsJsonAsync("/auth/token", corpo, TestContext.Current.CancellationToken);

    private static Task<JsonElement> LerAsync(HttpResponseMessage resposta) =>
        resposta.Content.ReadFromJsonAsync<JsonElement>(TestContext.Current.CancellationToken);
}
