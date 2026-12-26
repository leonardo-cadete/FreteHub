using System.Net;
using FreteHub.Cargas.Infra;
using FreteHub.Contracts.Eventos.Alocacao;
using FreteHub.Testes.Integracao.Infra;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FreteHub.Testes.Integracao.Cargas;

public class EncerrarCargaTestes(FreteHubApi api)
{
    [Theory]
    [InlineData("cancelar", "Cancelada", "CargaCancelada")]
    [InlineData("entregar", "Entregue", "CargaEntregue")]
    public async Task Repetir_devolve_200_com_o_estado_atual_e_grava_um_so_evento(string acao, string status, string evento)
    {
        var embarcador = await api.EntrarComoAsync("embarcador1");
        var id = await new CargaDeTeste().PublicarAsync(embarcador);
        await api.EntregarAsync(new AlocacaoConfirmada(Guid.NewGuid(), id, Numero: 1));

        var primeira = await embarcador.PostarAsync($"/cargas/{id}/{acao}").LerAsync(HttpStatusCode.OK);
        var segunda = await embarcador.PostarAsync($"/cargas/{id}/{acao}").LerAsync(HttpStatusCode.OK);

        Assert.Equal(status, primeira.GetProperty("status").GetString());
        Assert.Equal(primeira.ToString(), segunda.ToString());
        Assert.Equal(["CargaPublicada", evento], await api.EventosDaCargaAsync(id));
    }

    [Theory]
    [InlineData("cancelar", "CargaCancelada")]
    [InlineData("entregar", "CargaEntregue")]
    public async Task Repetir_ao_mesmo_tempo_tambem_devolve_200(string acao, string evento)
    {
        var embarcador = await api.EntrarComoAsync("embarcador1");
        var id = await new CargaDeTeste().PublicarAsync(embarcador);
        await api.EntregarAsync(new AlocacaoConfirmada(Guid.NewGuid(), id, Numero: 1));

        var respostas = await Task.WhenAll(Enumerable.Range(0, 10).Select(_ => embarcador.PostarAsync($"/cargas/{id}/{acao}")));

        Assert.All(respostas, resposta => Assert.Equal(HttpStatusCode.OK, resposta.StatusCode));
        Assert.Equal(["CargaPublicada", evento], await api.EventosDaCargaAsync(id));
    }

    [Fact]
    public async Task Entregar_carga_sem_alocacao_devolve_422()
    {
        var embarcador = await api.EntrarComoAsync("embarcador1");
        var id = await new CargaDeTeste().PublicarAsync(embarcador);

        await embarcador.PostarAsync($"/cargas/{id}/entregar").LerAsync(HttpStatusCode.UnprocessableEntity);
    }

    [Theory]
    [InlineData("cancelar")]
    [InlineData("entregar")]
    public async Task Embarcador_nao_mexe_em_carga_de_outro(string acao)
    {
        var id = await new CargaDeTeste().PublicarAsync(await api.EntrarComoAsync("embarcador1"));
        var concorrente = await api.EntrarComoAsync("embarcador2");

        await concorrente.PostarAsync($"/cargas/{id}/{acao}").LerAsync(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Mudancas_simultaneas_na_mesma_carga_nao_se_sobrepoem()
    {
        var id = await new CargaDeTeste().PublicarAsync(await api.EntrarComoAsync("embarcador1"));
        await using var escopoDoEmbarcador = api.Services.CreateAsyncScope();
        await using var escopoDaAlocacao = api.Services.CreateAsyncScope();
        var doEmbarcador = escopoDoEmbarcador.ServiceProvider.GetRequiredService<CargasDbContext>();
        var daAlocacao = escopoDaAlocacao.ServiceProvider.GetRequiredService<CargasDbContext>();
        var cancellationToken = TestContext.Current.CancellationToken;

        // Os dois leem a carga ainda publicada. O embarcador cancela primeiro.
        (await doEmbarcador.Cargas.SingleAsync(c => c.Id == id, cancellationToken)).Cancelar();
        (await daAlocacao.Cargas.SingleAsync(c => c.Id == id, cancellationToken)).ConfirmarAlocacao(Guid.NewGuid(), 1);
        await doEmbarcador.SaveChangesAsync(cancellationToken);

        await Assert.ThrowsAsync<DbUpdateConcurrencyException>(() => daAlocacao.SaveChangesAsync(cancellationToken));
    }
}
