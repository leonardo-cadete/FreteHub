using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FreteHub.Testes.Integracao.Infra;

namespace FreteHub.Testes.Integracao;

public class ContratoDaApiTestes(FreteHubApi api)
{
    [Fact]
    public async Task Swagger_descreve_os_endpoints_da_versao_1()
    {
        var documento = await api.CreateClient().GetFromJsonAsync<JsonElement>(
            "/swagger/v1/swagger.json", TestContext.Current.CancellationToken);

        Assert.True(documento.GetProperty("paths").TryGetProperty("/auth/token", out _));
    }

    [Fact]
    public async Task Swagger_mostra_os_valores_dos_enums_por_nome()
    {
        var documento = await api.CreateClient().GetFromJsonAsync<JsonElement>(
            "/swagger/v1/swagger.json", TestContext.Current.CancellationToken);

        var tipos = documento.GetProperty("components").GetProperty("schemas").GetProperty("TipoDeVeiculo").GetProperty("enum");
        Assert.Equal(["Bau", "Sider", "Graneleiro", "Refrigerado"], tipos.EnumerateArray().Select(tipo => tipo.ToString()));
    }

    [Fact]
    public async Task Swagger_exige_o_cabecalho_de_idempotencia_ao_publicar_carga()
    {
        var documento = await api.CreateClient().GetFromJsonAsync<JsonElement>(
            "/swagger/v1/swagger.json", TestContext.Current.CancellationToken);

        var parametros = documento.GetProperty("paths").GetProperty("/cargas").GetProperty("post").GetProperty("parameters");
        var cabecalho = parametros.EnumerateArray().Single(p => p.GetProperty("name").GetString() == "Idempotency-Key");
        Assert.True(cabecalho.GetProperty("required").GetBoolean());
    }

    [Fact]
    public async Task Swagger_mostra_401_e_403_em_toda_rota_que_exige_token()
    {
        var documento = await api.CreateClient().GetFromJsonAsync<JsonElement>(
            "/swagger/v1/swagger.json", TestContext.Current.CancellationToken);

        var operacoes = documento.GetProperty("paths").EnumerateObject()
            .Where(rota => rota.Name != "/auth/token")
            .SelectMany(rota => rota.Value.EnumerateObject()
                .Select(operacao => (Nome: $"{operacao.Name} {rota.Name}", Respostas: operacao.Value.GetProperty("responses"))))
            .ToArray();

        Assert.Equal(15, operacoes.Length);
        Assert.All(operacoes, operacao => Assert.True(
            operacao.Respostas.TryGetProperty("401", out _) && operacao.Respostas.TryGetProperty("403", out _), operacao.Nome));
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
