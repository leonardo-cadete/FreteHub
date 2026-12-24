using System.Net;
using FreteHub.Testes.Integracao.Infra;

namespace FreteHub.Testes.Integracao.Cargas;

public class ObterCargaTestes(FreteHubApi api)
{
    [Fact]
    public async Task Devolve_tudo_o_que_foi_publicado_com_a_janela_em_utc()
    {
        var embarcador = await api.EntrarComoAsync("embarcador1");
        var inicio = new DateTimeOffset(2090, 1, 10, 9, 0, 0, TimeSpan.FromHours(-3));
        var id = await new CargaDeTeste
        {
            Origem = new(" Sorriso ", -12.54, -55.72),
            PesoKg = 12_000.5m,
            Tipo = "Granel",
            JanelaDeColeta = new(inicio, inicio.AddHours(8))
        }.PublicarAsync(embarcador);

        var carga = await embarcador.BuscarAsync($"/cargas/{id}").LerAsync(HttpStatusCode.OK);

        Assert.Equal("e0000000-0000-0000-0000-000000000001", carga.GetProperty("embarcadorId").GetString());
        Assert.Equal("""{"cidade":"Sorriso","latitude":-12.54,"longitude":-55.72}""", carga.GetProperty("origem").ToString());
        Assert.Equal("""{"cidade":"Santos","latitude":-23.96,"longitude":-46.33}""", carga.GetProperty("destino").ToString());
        Assert.Equal(12_000.5m, carga.GetProperty("pesoKg").GetDecimal());
        Assert.Equal(5, carga.GetProperty("volumeM3").GetDecimal());
        Assert.Equal("Granel", carga.GetProperty("tipo").GetString());
        Assert.Equal("Publicada", carga.GetProperty("status").GetString());
        Assert.Equal("2090-01-10T12:00:00+00:00", carga.GetProperty("janelaDeColeta").GetProperty("inicio").GetString());
    }

    [Fact]
    public async Task Carga_de_outro_embarcador_parece_nao_existir_mas_o_operador_a_ve()
    {
        var id = await new CargaDeTeste().PublicarAsync(await api.EntrarComoAsync("embarcador1"));

        await (await api.EntrarComoAsync("embarcador2")).BuscarAsync($"/cargas/{id}").LerAsync(HttpStatusCode.NotFound);
        await (await api.EntrarComoAsync("operador")).BuscarAsync($"/cargas/{id}").LerAsync(HttpStatusCode.OK);
        await (await api.EntrarComoAsync("transportadora1")).BuscarAsync($"/cargas/{id}").LerAsync(HttpStatusCode.Forbidden);
    }
}
