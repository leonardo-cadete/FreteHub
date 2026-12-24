using System.Net;
using FreteHub.Testes.Integracao.Infra;

namespace FreteHub.Testes.Integracao;

public class SaudeTestes(FreteHubApi api)
{
    [Fact]
    public async Task Health_responde_sem_autenticacao()
    {
        var resposta = await api.CreateClient().GetAsync("/health", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, resposta.StatusCode);
    }
}
