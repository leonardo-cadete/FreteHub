using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Options;

namespace FreteHub.Testes.Integracao;

public class ConfiguracaoDeJwtTestes
{
    [Fact]
    public async Task Fora_de_desenvolvimento_a_api_nao_sobe_sem_chave()
    {
        await using var api = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(host => host.UseEnvironment("Production"));

        var erro = Assert.Throws<OptionsValidationException>(() => api.CreateClient());

        Assert.Contains("Informe Jwt:Chave.", erro.Message);
    }
}
