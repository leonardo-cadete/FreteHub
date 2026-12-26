using System.Net;
using FreteHub.Api.Outbox;
using FreteHub.Contracts.Comum;
using FreteHub.Contracts.Comum.Outbox;
using FreteHub.Contracts.Eventos.Frota;
using FreteHub.Frota;
using FreteHub.Frota.Infra;
using FreteHub.Testes.Integracao.Frota;
using FreteHub.Testes.Integracao.Infra;
using Mediator;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace FreteHub.Testes.Integracao;

public class CorrelacaoTestes(FreteHubApi api)
{
    private const string Cabecalho = "X-Correlation-Id";

    [Fact]
    public async Task Devolve_o_identificador_enviado_por_quem_chama()
    {
        Assert.Equal("pedido-123", await ObterCorrelacaoAsync("pedido-123"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("texto com espaco")]
    public async Task Gera_um_identificador_quando_nao_recebe_um_valido(string? enviado)
    {
        var correlacaoId = await ObterCorrelacaoAsync(enviado);

        Assert.True(Guid.TryParse(correlacaoId, out _));
    }

    [Fact]
    public async Task Evento_guarda_o_identificador_da_requisicao_que_o_gerou()
    {
        var correlacaoId = Guid.NewGuid().ToString("N");
        var transportadora = await api.EntrarComoAsync("transportadora1");
        transportadora.DefaultRequestHeaders.Add(Cabecalho, correlacaoId);

        await transportadora.PostarAsync("/frota/veiculos", new VeiculoDeTeste()).LerAsync(HttpStatusCode.Created);

        await using var escopo = api.Services.CreateAsyncScope();
        var mensagem = await escopo.ServiceProvider.GetRequiredService<FrotaDbContext>().Outbox
            .SingleAsync(mensagem => mensagem.CorrelacaoId == correlacaoId, TestContext.Current.CancellationToken);
        Assert.Equal(nameof(VeiculoCadastrado), mensagem.Tipo);
    }

    [Fact]
    public async Task Consumidor_trabalha_com_o_identificador_do_evento_que_recebeu()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var consumidor = new ConsumidorQueAnotaACorrelacao();
        await using var instancia = await api.CriarBancoIsoladoAsync(
            "correlacao", servicos => servicos.AddFrota().AddSingleton<IPublisher>(consumidor));
        await using var escopo = instancia.CreateAsyncScope();
        var frota = escopo.ServiceProvider.GetRequiredService<FrotaDbContext>();
        await frota.Database.MigrateAsync(cancellationToken);
        foreach (var correlacaoId in new[] { "pedido-1", null, "pedido-2" })
        {
            Correlacao.Atual = correlacaoId;
            var retrato = new RetratoDoVeiculo(Guid.NewGuid(), 1, TipoDeVeiculo.Bau, 1_000, 5, 0, 0, Ativo: true);
            frota.Outbox.Add(MensagemOutbox.De(new VeiculoCadastrado(retrato), DateTimeOffset.UtcNow));
            await frota.SaveChangesAsync(cancellationToken);
        }

        Correlacao.Atual = "de quem iniciou o despachante";
        using var despachante = new DespachanteDoOutbox<FrotaDbContext>(
            instancia.GetRequiredService<IServiceScopeFactory>(), TimeProvider.System, NullLogger<DespachanteDoOutbox<FrotaDbContext>>.Instance);
        await despachante.StartAsync(cancellationToken);
        await Espera.AteAsync(
            () => frota.Outbox.CountAsync(mensagem => mensagem.ProcessadoEm != null, cancellationToken),
            entregues => entregues == 3);
        await despachante.StopAsync(cancellationToken);

        Assert.Equal(["pedido-1", null, "pedido-2"], consumidor.Anotados);
    }

    private async Task<string> ObterCorrelacaoAsync(string? enviado)
    {
        var requisicao = new HttpRequestMessage(HttpMethod.Get, "/health");
        if (enviado is not null)
        {
            requisicao.Headers.TryAddWithoutValidation(Cabecalho, enviado);
        }

        var resposta = await api.CreateClient().SendAsync(requisicao, TestContext.Current.CancellationToken);

        return resposta.Headers.GetValues(Cabecalho).Single();
    }

    private sealed class ConsumidorQueAnotaACorrelacao : IPublisher
    {
        public List<string?> Anotados { get; } = [];

        public ValueTask Publish(object notification, CancellationToken cancellationToken = default)
        {
            Anotados.Add(Correlacao.Atual);
            return ValueTask.CompletedTask;
        }

        public ValueTask Publish<TNotification>(TNotification notification, CancellationToken cancellationToken = default)
            where TNotification : INotification => Publish((object)notification, cancellationToken);
    }
}
