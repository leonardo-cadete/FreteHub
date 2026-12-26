using System.Net;
using FreteHub.Testes.Integracao.Infra;

namespace FreteHub.Testes.Integracao.Alocacao;

/// <summary>
/// O banco é dividido com os outros testes, e aqui é a API que escolhe o veículo. As cargas são grandes demais
/// para os veículos alheios: só cabem no que o próprio teste criou.
/// </summary>
public class AlocarAutomaticamenteTestes(FreteHubApi api)
{
    private const decimal PesoExclusivoKg = 900_000;

    [Fact]
    public async Task Escolhe_o_veiculo_explica_o_motivo_e_ao_repetir_devolve_a_mesma_alocacao()
    {
        var operador = await api.EntrarComoAsync("operador");
        var veiculo = await api.CriarVeiculoAsync(pesoKg: PesoExclusivoKg);
        var cargaId = await api.CriarCargaAsync(pesoKg: PesoExclusivoKg);

        var resposta = await operador.PostarAsync("/alocacoes/automatica", new { cargaId });
        var criada = await resposta.LerAsync(HttpStatusCode.Created);
        var repetida = await operador.PostarAsync("/alocacoes/automatica", new { cargaId }).LerAsync(HttpStatusCode.OK);

        var id = criada.GetProperty("id").GetGuid();
        Assert.Equal($"/alocacoes/{id}", resposta.Headers.Location?.ToString());
        Assert.Equal(veiculo, criada.GetProperty("veiculoId").GetGuid());
        Assert.NotEmpty(criada.GetProperty("recomendacao").GetProperty("justificativa").GetString()!);
        Assert.Equal(id, repetida.GetProperty("id").GetGuid());
        Assert.Equal(1, await api.AlocacoesAtivasAsync(veiculo));
    }

    [Fact]
    public async Task Sem_veiculo_que_leve_a_carga_devolve_409()
    {
        var cargaId = await api.CriarCargaAsync(pesoKg: 100 * PesoExclusivoKg);

        await (await api.EntrarComoAsync("operador")).PostarAsync("/alocacoes/automatica", new { cargaId }).LerAsync(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Carga_desconhecida_devolve_404_e_ausente_400()
    {
        var operador = await api.EntrarComoAsync("operador");

        await operador.PostarAsync("/alocacoes/automatica", new { cargaId = Guid.NewGuid() }).LerAsync(HttpStatusCode.NotFound);
        await operador.PostarAsync("/alocacoes/automatica").LerAsync(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task So_o_operador_aloca() =>
        await (await api.EntrarComoAsync("embarcador1"))
            .PostarAsync("/alocacoes/automatica", new { cargaId = Guid.NewGuid() }).LerAsync(HttpStatusCode.Forbidden);
}
