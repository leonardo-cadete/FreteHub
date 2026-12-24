using System.Net;
using System.Net.Http.Json;
using FreteHub.Testes.Integracao.Infra;

namespace FreteHub.Testes.Integracao.Frota;

public class AlterarVeiculoTestes(FreteHubApi api)
{
    [Fact]
    public async Task Alteracao_atualiza_o_veiculo_e_grava_evento_de_versao_maior()
    {
        var transportadora = await api.EntrarComoAsync("transportadora1");
        var original = new VeiculoDeTeste();
        var id = await original.CadastrarAsync(transportadora);

        await AlterarAsync(transportadora, id, original with { CapacidadePesoKg = 8_000 }).LerAsync(HttpStatusCode.NoContent);

        var veiculo = await transportadora.BuscarAsync($"/frota/veiculos/{id}").LerAsync(HttpStatusCode.OK);
        Assert.Equal(8_000, veiculo.GetProperty("capacidadePesoKg").GetDecimal());
        Assert.Equal(["VeiculoCadastrado v1", "VeiculoAlterado v2"], await api.EventosDoVeiculoAsync(id));
    }

    [Fact]
    public async Task Alteracoes_simultaneas_nunca_se_sobrepoem_em_silencio()
    {
        var transportadora = await api.EntrarComoAsync("transportadora1");
        var original = new VeiculoDeTeste();
        var id = await original.CadastrarAsync(transportadora);

        var respostas = await Task.WhenAll(Enumerable.Range(1, 10)
            .Select(peso => AlterarAsync(transportadora, id, original with { CapacidadePesoKg = peso })));

        Assert.All(respostas, resposta => Assert.Contains(resposta.StatusCode, new[] { HttpStatusCode.NoContent, HttpStatusCode.Conflict }));
        var aceitas = respostas.Count(resposta => resposta.StatusCode == HttpStatusCode.NoContent);
        Assert.Equal(1 + aceitas, (await api.EventosDoVeiculoAsync(id)).Distinct().Count());
    }

    [Fact]
    public async Task Transportadora_nao_altera_veiculo_de_outra()
    {
        var veiculo = new VeiculoDeTeste();
        var id = await veiculo.CadastrarAsync(await api.EntrarComoAsync("transportadora1"));

        await AlterarAsync(await api.EntrarComoAsync("transportadora2"), id, veiculo).LerAsync(HttpStatusCode.NotFound);
    }

    private static Task<HttpResponseMessage> AlterarAsync(HttpClient cliente, Guid id, VeiculoDeTeste veiculo) =>
        cliente.PutAsJsonAsync($"/frota/veiculos/{id}", veiculo, TestContext.Current.CancellationToken);
}
