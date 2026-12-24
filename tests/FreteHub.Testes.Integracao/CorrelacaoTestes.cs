using Microsoft.AspNetCore.Mvc.Testing;

namespace FreteHub.Testes.Integracao;

public class CorrelacaoTestes(WebApplicationFactory<Program> api) : IClassFixture<WebApplicationFactory<Program>>
{
    private const string Cabecalho = "X-Correlation-Id";

    [Fact]
    public async Task Devolve_o_identificador_enviado_por_quem_chama()
    {
        Assert.Equal("pedido-123", await ObterCorrelacaoAsync("pedido-123"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("texto com espaco")]
    public async Task Gera_um_identificador_quando_nao_recebe_um_valido(string? enviado)
    {
        var correlacaoId = await ObterCorrelacaoAsync(enviado);

        Assert.True(Guid.TryParse(correlacaoId, out _));
    }

    private async Task<string> ObterCorrelacaoAsync(string? enviado)
    {
        var requisicao = new HttpRequestMessage(HttpMethod.Get, "/health");
        if (enviado is not null)
        {
            requisicao.Headers.TryAddWithoutValidation(Cabecalho, enviado);
        }

        var resposta = await api.CreateClient().SendAsync(requisicao, TestContext.Current.CancellationToken);

        return resposta.Headers.GetValues(Cabecalho).Single();
    }
}
