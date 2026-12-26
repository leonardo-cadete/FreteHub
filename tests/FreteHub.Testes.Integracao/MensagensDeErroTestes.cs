using System.Net;
using System.Net.Http.Headers;
using System.Text;
using FreteHub.Testes.Integracao.Infra;

namespace FreteHub.Testes.Integracao;

/// <summary>Os erros que o ASP.NET gera sozinho também saem em português, sem nomes de tipos internos.</summary>
public class MensagensDeErroTestes(FreteHubApi api)
{
    private const string Desconhecido = "0f8fad5b-d9cb-469f-a165-70867728950e";

    [Theory]
    [InlineData("GET", "/cargas?status=Foo", 400, "Requisição inválida", "O valor \"Foo\" não é aceito em status.")]
    [InlineData("GET", "/cargas?pagina=x", 400, "Requisição inválida", "O valor \"x\" não é aceito em pagina.")]
    [InlineData("GET", "/alocacoes/recomendacoes", 400, "Requisição inválida", "Informe o parâmetro cargaId.")]
    [InlineData("GET", "/cargas?api-version=9", 400, "Versão da API inválida", "A versão disponível é a 1.")]
    [InlineData("POST", "/cargas", 403, "Sem permissão", "O seu papel não permite esta operação.")]
    [InlineData("GET", "/nao-existe", 404, "Rota não encontrada", "Confira o endereço e o formato do identificador.")]
    [InlineData("GET", "/cargas/" + Desconhecido, 404, "Recurso não encontrado", "Não há carga com o id " + Desconhecido + ".")]
    [InlineData("DELETE", "/cargas", 405, "Método não permitido", "Esta rota existe, mas não aceita este método HTTP.")]
    public async Task Erro_explica_o_que_corrigir(string metodo, string rota, int status, string titulo, string detalhe)
    {
        var operador = await api.EntrarComoAsync("operador");

        var problema = await operador
            .SendAsync(new HttpRequestMessage(new HttpMethod(metodo), rota), TestContext.Current.CancellationToken)
            .LerAsync((HttpStatusCode)status);

        Assert.Equal((titulo, detalhe), (problema.GetProperty("title").GetString(), problema.GetProperty("detail").GetString()));
    }

    [Theory]
    [InlineData("{ quebrado", "application/json", 400, "O corpo da requisição não é um JSON válido.")]
    [InlineData("texto", "text/plain", 415, "Envie o corpo como application/json.")]
    public async Task Corpo_ilegivel_e_explicado(string corpo, string formato, int status, string detalhe)
    {
        var conteudo = new StringContent(corpo, Encoding.UTF8, new MediaTypeHeaderValue(formato));

        var problema = await api.CreateClient().PostAsync("/auth/token", conteudo, TestContext.Current.CancellationToken)
            .LerAsync((HttpStatusCode)status);

        Assert.Equal(detalhe, problema.GetProperty("detail").GetString());
    }

    [Fact]
    public async Task Falta_de_token_e_senha_errada_tem_explicacoes_diferentes()
    {
        var anonimo = api.CreateClient();

        var semToken = await anonimo.BuscarAsync("/cargas").LerAsync(HttpStatusCode.Unauthorized);
        var senhaErrada = await anonimo.PostarAsync("/auth/token", new { login = "operador", senha = "x" }).LerAsync(HttpStatusCode.Unauthorized);

        Assert.Equal("Não autenticado", semToken.GetProperty("title").GetString());
        Assert.Equal("Login ou senha inválidos", senhaErrada.GetProperty("title").GetString());
    }
}
