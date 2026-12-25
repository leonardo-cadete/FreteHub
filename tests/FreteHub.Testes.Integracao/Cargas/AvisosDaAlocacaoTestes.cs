using System.Net;
using FreteHub.Contracts.Eventos.Alocacao;
using FreteHub.Testes.Integracao.Infra;

namespace FreteHub.Testes.Integracao.Cargas;

public class AvisosDaAlocacaoTestes(FreteHubApi api)
{
    [Fact]
    public async Task Avisos_atrasados_e_repetidos_nao_alteram_a_alocacao_atual()
    {
        var embarcador = await api.EntrarComoAsync("embarcador1");
        var carga = await new CargaDeTeste().PublicarAsync(embarcador);
        var primeira = Guid.NewGuid();
        var segunda = Guid.NewGuid();

        await api.EntregarAsync(new AlocacaoConfirmada(primeira, carga, Numero: 1));
        await api.EntregarAsync(new AlocacaoConfirmada(segunda, carga, Numero: 2));
        await api.EntregarAsync(new AlocacaoCancelada(primeira, carga, Numero: 1));
        await api.EntregarAsync(new AlocacaoConfirmada(primeira, carga, Numero: 1));
        Assert.Equal(("Alocada", segunda.ToString()), await LerAsync(embarcador, carga));

        await api.EntregarAsync(new AlocacaoCancelada(segunda, carga, Numero: 2));
        await api.EntregarAsync(new AlocacaoConfirmada(segunda, carga, Numero: 2));
        Assert.Equal(("Publicada", null), await LerAsync(embarcador, carga));
    }

    private static async Task<(string? Status, string? AlocacaoId)> LerAsync(HttpClient embarcador, Guid id)
    {
        var carga = await embarcador.BuscarAsync($"/cargas/{id}").LerAsync(HttpStatusCode.OK);

        return (carga.GetProperty("status").GetString(), carga.GetProperty("alocacaoId").GetString());
    }
}
