using System.Net;
using System.Text.Json;
using FreteHub.Alocacao.Domain;
using FreteHub.Testes.Integracao.Cargas;
using FreteHub.Testes.Integracao.Frota;
using FreteHub.Testes.Integracao.Infra;
using Microsoft.EntityFrameworkCore;

namespace FreteHub.Testes.Integracao.Alocacao;

/// <summary>Os três contextos juntos, só pela API: os eventos passam pelo outbox e pelo despachante.</summary>
public class FluxoCompletoTestes(FreteHubApi api)
{
    [Fact]
    public async Task Cancelar_a_alocacao_libera_a_capacidade_e_a_carga_pode_ser_realocada()
    {
        var (embarcador, operador, carga, veiculo) = await PrepararAsync();

        var primeira = await AlocarAsync(operador, carga, veiculo);
        await EsperarCargaAsync(embarcador, carga, "Alocada", primeira);
        Assert.Equal(new Medida(1_000, 5), await api.ReservadoNoVeiculoAsync(veiculo));

        var cancelada = await operador.PostarAsync($"/alocacoes/{primeira}/cancelar").LerAsync(HttpStatusCode.OK);
        var repetida = await operador.PostarAsync($"/alocacoes/{primeira}/cancelar").LerAsync(HttpStatusCode.OK);
        Assert.Equal("Cancelada", cancelada.GetProperty("status").GetString());
        Assert.Equal(cancelada.ToString(), repetida.ToString());
        await EsperarCargaAsync(embarcador, carga, "Publicada", alocacao: null);
        Assert.Equal(Medida.Zero, await api.ReservadoNoVeiculoAsync(veiculo));

        var segunda = await AlocarAsync(operador, carga, veiculo);
        Assert.NotEqual(primeira, segunda);
        await EsperarCargaAsync(embarcador, carga, "Alocada", segunda);
    }

    [Theory]
    [InlineData("cancelar", "Cancelada", HttpStatusCode.OK)]
    [InlineData("entregar", "Encerrada", HttpStatusCode.UnprocessableEntity)]
    public async Task Fim_da_carga_finaliza_a_alocacao_e_libera_a_capacidade(string acao, string status, HttpStatusCode aoCancelarDepois)
    {
        var (embarcador, operador, carga, veiculo) = await PrepararAsync();
        var alocacao = await AlocarAsync(operador, carga, veiculo);
        await EsperarCargaAsync(embarcador, carga, "Alocada", alocacao);

        await embarcador.PostarAsync($"/cargas/{carga}/{acao}").LerAsync(HttpStatusCode.OK);

        var finalizada = await Espera.AteAsync(
            () => operador.BuscarAsync($"/alocacoes/{alocacao}").LerAsync(HttpStatusCode.OK),
            lida => lida.GetProperty("status").GetString() == status);
        Assert.Equal(1_000, finalizada.GetProperty("pesoKg").GetDecimal());
        Assert.NotEqual(JsonValueKind.Null, finalizada.GetProperty("finalizadaEm").ValueKind);
        Assert.Equal(Medida.Zero, await api.ReservadoNoVeiculoAsync(veiculo));

        await operador.PostarAsync($"/alocacoes/{alocacao}/cancelar").LerAsync(aoCancelarDepois);
        await operador.PostarAsync("/alocacoes", new { cargaId = carga, veiculoId = veiculo }).LerAsync(HttpStatusCode.UnprocessableEntity);
    }

    private async Task<(HttpClient Embarcador, HttpClient Operador, Guid Carga, Guid Veiculo)> PrepararAsync()
    {
        var embarcador = await api.EntrarComoAsync("embarcador1");
        var veiculo = await new VeiculoDeTeste().CadastrarAsync(await api.EntrarComoAsync("transportadora1"));
        var carga = await new CargaDeTeste { PesoKg = 1_000, VolumeM3 = 5 }.PublicarAsync(embarcador);

        await Espera.AteAsync(
            () => api.LerDaAlocacaoAsync(async alocacao =>
                await alocacao.Veiculos.AnyAsync(v => v.Id == veiculo) && await alocacao.Cargas.AnyAsync(c => c.Id == carga)),
            chegaram => chegaram);

        return (embarcador, await api.EntrarComoAsync("operador"), carga, veiculo);
    }

    private static async Task<Guid> AlocarAsync(HttpClient operador, Guid cargaId, Guid veiculoId)
    {
        var alocacao = await operador.PostarAsync("/alocacoes", new { cargaId, veiculoId }).LerAsync(HttpStatusCode.Created);

        return alocacao.GetProperty("id").GetGuid();
    }

    private static Task EsperarCargaAsync(HttpClient embarcador, Guid carga, string status, Guid? alocacao) =>
        Espera.AteAsync(
            () => embarcador.BuscarAsync($"/cargas/{carga}").LerAsync(HttpStatusCode.OK),
            lida => lida.GetProperty("status").GetString() == status
                && lida.GetProperty("alocacaoId").GetString() == alocacao?.ToString());
}
