using System.Net;
using FreteHub.Testes.Integracao.Infra;

namespace FreteHub.Testes.Integracao.Frota;

public class AcessoAFrotaTestes(FreteHubApi api)
{
    [Fact]
    public async Task Veiculo_de_outra_transportadora_parece_nao_existir()
    {
        var id = await new VeiculoDeTeste().CadastrarAsync(await api.EntrarComoAsync("transportadora1"));
        var concorrente = await api.EntrarComoAsync("transportadora2");

        await concorrente.BuscarAsync($"/frota/veiculos/{id}").LerAsync(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Operador_consulta_qualquer_veiculo_mas_nao_cadastra()
    {
        var id = await new VeiculoDeTeste().CadastrarAsync(await api.EntrarComoAsync("transportadora1"));
        var operador = await api.EntrarComoAsync("operador");

        await operador.BuscarAsync($"/frota/veiculos/{id}").LerAsync(HttpStatusCode.OK);
        await operador.PostarAsync("/frota/veiculos", new VeiculoDeTeste()).LerAsync(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Sem_token_devolve_401()
    {
        await api.CreateClient().BuscarAsync($"/frota/veiculos/{Guid.NewGuid()}").LerAsync(HttpStatusCode.Unauthorized);
    }
}
