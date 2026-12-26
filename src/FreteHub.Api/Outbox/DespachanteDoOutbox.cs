using FreteHub.Api.Observabilidade;
using FreteHub.Contracts.Comum.Outbox;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace FreteHub.Api.Outbox;

/// <summary>
/// Entrega aos consumidores os eventos que um contexto gravou no seu outbox.
/// A garantia é de pelo menos uma entrega: se a API cair depois de entregar e antes de confirmar, o evento sai de novo.
/// </summary>
public sealed class DespachanteDoOutbox<TContext>(
    IServiceScopeFactory escopos,
    TimeProvider relogio,
    ILogger<DespachanteDoOutbox<TContext>> logger) : BackgroundService
    where TContext : DbContext
{
    private const int TamanhoDoLote = 100;

    private static readonly TimeSpan Intervalo = TimeSpan.FromMilliseconds(500);

    protected override async Task ExecuteAsync(CancellationToken encerramento)
    {
        while (!encerramento.IsCancellationRequested)
        {
            var despachadas = 0;

            try
            {
                despachadas = await DespacharLoteAsync(encerramento);
            }
            catch (Exception erro) when (!encerramento.IsCancellationRequested)
            {
                // Banco fora do ar, por exemplo. Sem este tratamento, a exceção derrubaria a API inteira.
                logger.LogError(erro, "Falha ao ler o outbox de {Contexto}", typeof(TContext).Name);
            }

            // Lote cheio indica que há mais à espera: segue sem pausa.
            if (despachadas < TamanhoDoLote)
            {
                await Task.Delay(Intervalo, relogio, encerramento);
            }
        }
    }

    private async Task<int> DespacharLoteAsync(CancellationToken cancellationToken)
    {
        await using var escopo = escopos.CreateAsyncScope();
        var contexto = escopo.ServiceProvider.GetRequiredService<TContext>();
        await using var transacao = await contexto.Database.BeginTransactionAsync(cancellationToken);

        var pendentes = await BloquearPendentesAsync(contexto, cancellationToken);
        foreach (var mensagem in pendentes)
        {
            await EntregarAsync(mensagem, cancellationToken);
        }

        await contexto.SaveChangesAsync(cancellationToken);
        await transacao.CommitAsync(cancellationToken);

        return pendentes.Count;
    }

    // SKIP LOCKED: com mais de uma instância da API, cada uma pega mensagens diferentes, sem esperar pela outra.
    private Task<List<MensagemOutbox>> BloquearPendentesAsync(TContext contexto, CancellationToken cancellationToken)
    {
        var schema = contexto.Model.GetDefaultSchema();

#pragma warning disable EF1002 // O schema vem do modelo, não de quem chama. Nomes de tabela não aceitam parâmetro.
        return contexto.Set<MensagemOutbox>()
            .FromSqlRaw(
                $$"""
                SELECT * FROM {{schema}}.outbox
                WHERE processado_em IS NULL
                  AND tentativas < {0}
                  AND (proxima_tentativa_em IS NULL OR proxima_tentativa_em <= {1})
                ORDER BY id
                LIMIT {2}
                FOR UPDATE SKIP LOCKED
                """,
                MensagemOutbox.LimiteDeTentativas,
                relogio.GetUtcNow(),
                TamanhoDoLote)
            .ToListAsync(cancellationToken);
#pragma warning restore EF1002
    }

    // Cada evento tem o seu escopo: a falha de um não contamina os seguintes.
    private async Task EntregarAsync(MensagemOutbox mensagem, CancellationToken cancellationToken)
    {
        using var correlacao = EscopoDeCorrelacao.Abrir(mensagem.CorrelacaoId);

        try
        {
            await using var escopo = escopos.CreateAsyncScope();
            await escopo.ServiceProvider.GetRequiredService<IPublisher>().Publish((object)mensagem.Abrir(), cancellationToken);

            mensagem.MarcarComoProcessada(relogio.GetUtcNow());

            // Só o que veio de uma requisição: o seed encheria o log com uma linha por veículo.
            if (mensagem.CorrelacaoId is not null)
            {
                logger.LogInformation("Evento {Evento} {MensagemId} entregue", mensagem.Tipo, mensagem.Id);
            }
        }
        catch (Exception erro) when (!cancellationToken.IsCancellationRequested)
        {
            mensagem.RegistrarFalha(erro.GetBaseException().Message, relogio.GetUtcNow());

            logger.Log(
                mensagem.Esgotada ? LogLevel.Error : LogLevel.Warning,
                erro,
                "Falha ao entregar {Evento} {MensagemId}, tentativa {Tentativa} de {Limite}",
                mensagem.Tipo,
                mensagem.Id,
                mensagem.Tentativas,
                MensagemOutbox.LimiteDeTentativas);
        }
    }
}
