using System.Net;
using FreteHub.Alocacao.Domain;
using FreteHub.Contracts.Eventos.Cargas;
using FreteHub.Testes.Integracao.Infra;

namespace FreteHub.Testes.Integracao.Alocacao;

/// <summary>O desafio central: muitos pedidos ao mesmo tempo, e nenhum veículo acima do limite.</summary>
public class ConcorrenciaDaAlocacaoTestes(FreteHubApi api)
{
    [Theory]
    [InlineData(1_000, 1, "peso")]
    [InlineData(100, 5, "volume")]
    public async Task Cinquenta_cargas_disputam_um_veiculo_em_que_cabem_dez(decimal pesoKg, decimal volumeM3, string limite)
    {
        var veiculo = await api.CriarVeiculoAsync(pesoKg: 10_000, volumeM3: 50);
        var cargas = await Task.WhenAll(Enumerable.Range(0, 50).Select(_ => api.CriarCargaAsync(pesoKg, volumeM3)));
        var operador = await api.EntrarComoAsync("operador");

        var respostas = await Task.WhenAll(cargas.Select(carga => AlocarAsync(operador, carga, veiculo)));

        Assert.True(10 == Contar(respostas, HttpStatusCode.Created), $"Deveriam caber exatamente 10 cargas por {limite}.");
        Assert.Equal(40, Contar(respostas, HttpStatusCode.Conflict));
        Assert.Equal(new Medida(10 * pesoKg, 10 * volumeM3), await api.ReservadoNoVeiculoAsync(veiculo));
        Assert.Equal(10, await api.AlocacoesAtivasAsync(veiculo));
    }

    [Fact]
    public async Task Mesmo_pedido_repetido_ao_mesmo_tempo_reserva_uma_so_vez()
    {
        var veiculo = await api.CriarVeiculoAsync();
        var carga = await api.CriarCargaAsync(pesoKg: 1_000, volumeM3: 5);
        var operador = await api.EntrarComoAsync("operador");

        var respostas = await Task.WhenAll(Enumerable.Range(0, 20).Select(_ => AlocarAsync(operador, carga, veiculo)));

        Assert.Equal(1, Contar(respostas, HttpStatusCode.Created));
        Assert.Equal(19, Contar(respostas, HttpStatusCode.OK));
        Assert.Equal(new Medida(1_000, 5), await api.ReservadoNoVeiculoAsync(veiculo));
    }

    [Fact]
    public async Task Mesma_carga_disputada_por_varios_veiculos_fica_com_um_so()
    {
        var veiculos = await Task.WhenAll(Enumerable.Range(0, 20).Select(_ => api.CriarVeiculoAsync()));
        var carga = await api.CriarCargaAsync();
        var operador = await api.EntrarComoAsync("operador");

        var respostas = await Task.WhenAll(veiculos.Select(veiculo => AlocarAsync(operador, carga, veiculo)));

        Assert.Equal(1, Contar(respostas, HttpStatusCode.Created));
        Assert.Equal(19, Contar(respostas, HttpStatusCode.Conflict));
        var ativas = await Task.WhenAll(veiculos.Select(api.AlocacoesAtivasAsync));
        Assert.Equal(1, ativas.Sum());
    }

    [Fact]
    public async Task Alocar_cancelar_e_encerrar_ao_mesmo_tempo_mantem_a_conta_do_veiculo_certa()
    {
        var veiculo = await api.CriarVeiculoAsync(pesoKg: 10_000, volumeM3: 50);
        var operador = await api.EntrarComoAsync("operador");
        var retratos = Enumerable.Range(0, 10)
            .Select(_ => new RetratoDaCarga(Guid.NewGuid(), TipoDeCarga.Seca, 1_000, 5, -12.54, -55.72))
            .ToArray();
        await Task.WhenAll(retratos.Select(retrato => api.EntregarAsync(new CargaPublicada(retrato))));
        var alocadas = await Task.WhenAll(retratos.Select(async retrato =>
            (await AlocarAsync(operador, retrato.CargaId, veiculo).LerAsync(HttpStatusCode.Created)).GetProperty("id").GetGuid()));
        var novas = await Task.WhenAll(Enumerable.Range(0, 10).Select(_ => api.CriarCargaAsync(pesoKg: 1_000, volumeM3: 5)));

        // As cinco primeiras são canceladas pelo operador e também entregues; cada uma só pode ser devolvida uma vez.
        var cancelamentos = alocadas.Take(5).Select(id => operador.PostarAsync($"/alocacoes/{id}/cancelar")).ToArray();
        var entregas = retratos.Take(5).Select(retrato => api.EntregarAsync(new CargaEntregue(retrato))).ToArray();
        var alocacoes = novas.Select(carga => AlocarAsync(operador, carga, veiculo)).ToArray();
        await Task.WhenAll(entregas);
        var respostas = (await Task.WhenAll(cancelamentos)).Concat(await Task.WhenAll(alocacoes));

        Assert.DoesNotContain(respostas, resposta => resposta.StatusCode == HttpStatusCode.InternalServerError);
        var ativas = await api.AlocacoesAtivasAsync(veiculo);
        Assert.InRange(ativas, 5, 10);
        Assert.Equal(new Medida(ativas * 1_000, ativas * 5), await api.ReservadoNoVeiculoAsync(veiculo));
    }

    private static Task<HttpResponseMessage> AlocarAsync(HttpClient operador, Guid cargaId, Guid veiculoId) =>
        operador.PostarAsync("/alocacoes", new { cargaId, veiculoId });

    private static int Contar(HttpResponseMessage[] respostas, HttpStatusCode status) =>
        respostas.Count(resposta => resposta.StatusCode == status);
}
