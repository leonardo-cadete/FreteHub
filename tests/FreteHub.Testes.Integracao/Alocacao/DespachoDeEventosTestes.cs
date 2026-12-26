using System.Net;
using System.Net.Http.Json;
using FreteHub.Frota.Infra;
using FreteHub.Testes.Integracao.Cargas;
using FreteHub.Testes.Integracao.Frota;
using FreteHub.Testes.Integracao.Infra;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FreteHub.Testes.Integracao.Alocacao;

/// <summary>Da chamada HTTP até a cópia local, passando pelo outbox e pelo despachante.</summary>
public class DespachoDeEventosTestes(FreteHubApi api)
{
    [Fact]
    public async Task Mudancas_do_veiculo_chegam_a_alocacao()
    {
        var transportadora = await api.EntrarComoAsync("transportadora1");
        var veiculo = new VeiculoDeTeste();
        var id = await veiculo.CadastrarAsync(transportadora);
        await transportadora.PutAsJsonAsync($"/frota/veiculos/{id}", veiculo with { CapacidadePesoKg = 7_000 }, TestContext.Current.CancellationToken)
            .LerAsync(HttpStatusCode.NoContent);
        await transportadora.PostarAsync($"/frota/veiculos/{id}/inativar").LerAsync(HttpStatusCode.NoContent);

        var copia = await Espera.AteAsync(
            () => api.LerDaAlocacaoAsync(alocacao => alocacao.Veiculos.SingleOrDefaultAsync(v => v.Id == id)),
            lido => lido?.Versao == 3);

        Assert.Equal((7_000, false), (copia!.Capacidade.PesoKg, copia.Ativo));
    }

    [Fact]
    public async Task Publicacao_e_cancelamento_da_carga_chegam_a_alocacao()
    {
        var embarcador = await api.EntrarComoAsync("embarcador1");
        var id = await new CargaDeTeste().PublicarAsync(embarcador);

        await Espera.AteAsync(
            () => api.LerDaAlocacaoAsync(alocacao => alocacao.Cargas.SingleOrDefaultAsync(c => c.Id == id)),
            copia => copia is { Encerrada: false });

        await embarcador.PostarAsync($"/cargas/{id}/cancelar").LerAsync(HttpStatusCode.OK);

        await Espera.AteAsync(
            () => api.LerDaAlocacaoAsync(alocacao => alocacao.Cargas.SingleOrDefaultAsync(c => c.Id == id)),
            copia => copia is { Encerrada: true });
    }

    [Fact]
    public async Task Evento_que_falha_e_reagendado_e_nao_segura_os_seguintes()
    {
        await using var escopo = api.Services.CreateAsyncScope();
        var frota = escopo.ServiceProvider.GetRequiredService<FrotaDbContext>();
        await frota.Database.ExecuteSqlAsync(
            $"INSERT INTO frota.outbox (tipo, conteudo, ocorrido_em, tentativas) VALUES ('EventoDesconhecido', '{{}}', now(), 0)",
            TestContext.Current.CancellationToken);

        var seguinte = await new VeiculoDeTeste().CadastrarAsync(await api.EntrarComoAsync("transportadora1"));

        await Espera.AteAsync(
            () => api.LerDaAlocacaoAsync(alocacao => alocacao.Veiculos.AnyAsync(v => v.Id == seguinte)),
            chegou => chegou);

        // A falha só é gravada no fim do lote, um pouco depois de o veículo chegar.
        var comFalha = await Espera.AteAsync(
            () => frota.Outbox.AsNoTracking().SingleAsync(mensagem => mensagem.Tipo == "EventoDesconhecido"),
            mensagem => mensagem.ProximaTentativaEm is not null);
        Assert.Null(comFalha.ProcessadoEm);
        Assert.Contains("EventoDesconhecido", comFalha.UltimoErro);
    }
}
