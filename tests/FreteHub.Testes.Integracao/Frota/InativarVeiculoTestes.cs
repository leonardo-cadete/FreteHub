using System.Net;
using System.Net.Http.Json;
using FreteHub.Testes.Integracao.Infra;

namespace FreteHub.Testes.Integracao.Frota;

public class InativarVeiculoTestes(FreteHubApi api)
{
    [Fact]
    public async Task Inativar_duas_vezes_grava_um_so_evento()
    {
        var transportadora = await api.EntrarComoAsync("transportadora1");
        var id = await new VeiculoDeTeste().CadastrarAsync(transportadora);

        await transportadora.PostarAsync($"/frota/veiculos/{id}/inativar").LerAsync(HttpStatusCode.NoContent);
        await transportadora.PostarAsync($"/frota/veiculos/{id}/inativar").LerAsync(HttpStatusCode.NoContent);

        var veiculo = await transportadora.BuscarAsync($"/frota/veiculos/{id}").LerAsync(HttpStatusCode.OK);
        Assert.Equal("Inativo", veiculo.GetProperty("status").GetString());
        Assert.Equal(["VeiculoCadastrado v1", "VeiculoInativado v2"], await api.EventosDoVeiculoAsync(id));
    }

    [Fact]
    public async Task Veiculo_inativo_nao_pode_ser_alterado()
    {
        var transportadora = await api.EntrarComoAsync("transportadora1");
        var veiculo = new VeiculoDeTeste();
        var id = await veiculo.CadastrarAsync(transportadora);
        await transportadora.PostarAsync($"/frota/veiculos/{id}/inativar");

        await transportadora.PutAsJsonAsync($"/frota/veiculos/{id}", veiculo, TestContext.Current.CancellationToken)
            .LerAsync(HttpStatusCode.UnprocessableEntity);
    }

    [Fact]
    public async Task Transportadora_nao_inativa_veiculo_de_outra()
    {
        var id = await new VeiculoDeTeste().CadastrarAsync(await api.EntrarComoAsync("transportadora1"));
        var concorrente = await api.EntrarComoAsync("transportadora2");

        await concorrente.PostarAsync($"/frota/veiculos/{id}/inativar").LerAsync(HttpStatusCode.NotFound);
    }
}
