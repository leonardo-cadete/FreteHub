using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FreteHub.Testes.Integracao;

public class SaudeTestes(WebApplicationFactory<Program> api) : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task Health_responde_sem_autenticacao()
    {
        var resposta = await api.CreateClient().GetAsync("/health", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
    }
}
