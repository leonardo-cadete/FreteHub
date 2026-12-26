using FreteHub.Alocacao.Domain;
using FreteHub.Alocacao.Domain.Score;
using FreteHub.Contracts.Comum.Erros;
using FreteHub.Contracts.Eventos.Alocacao;
using Mediator;

namespace FreteHub.Alocacao.Features.AlocarAutomaticamente;

public sealed class AlocarAutomaticamenteHandler(
    ILeituraParaRecomendacao leitura,
    MotorDeRecomendacao motor,
    IRepositorioDeAlocacoes alocacoes,
    TimeProvider relogio) : ICommandHandler<AlocarAutomaticamenteCommand, AlocarAutomaticamenteResult>
{
    private const int LimiteDeTentativas = 3;

    public async ValueTask<AlocarAutomaticamenteResult> Handle(AlocarAutomaticamenteCommand comando, CancellationToken cancellationToken)
    {
        // Sem bloquear nada: escolher demora mais do que reservar, e ninguém precisa esperar por isso.
        var recomendacoes = await RecomendarAsync(comando.CargaId, cancellationToken);

        // Depois de recomendar, e não antes: se um pedido igual acabou de ocupar o último veículo, é aqui que ele aparece.
        if (await alocacoes.ObterAtivaDaCargaAsync(comando.CargaId, cancellationToken) is { } existente)
        {
            return Repetir(existente);
        }

        foreach (var recomendacao in recomendacoes)
        {
            if (await TentarAsync(comando.CargaId, recomendacao, cancellationToken) is { } resultado)
            {
                return resultado;
            }
        }

        throw new ConflitoException(recomendacoes.Count == 0
            ? "Nenhum veículo pode levar esta carga agora."
            : "Os veículos recomendados deixaram de estar disponíveis durante a tentativa. Tente de novo.");
    }

    private async Task<IReadOnlyList<Recomendacao>> RecomendarAsync(Guid cargaId, CancellationToken cancellationToken)
    {
        var carga = await leitura.ObterCargaAsync(cargaId, cancellationToken);
        carga.ExigirAberta();

        return await motor.EscolherAsync(
            carga,
            leitura.LerCandidatos(FiltroEliminatorio.Para(carga)),
            LimiteDeTentativas,
            cancellationToken);
    }

    /// <summary>
    /// Cada tentativa tem a sua transação, e desfazê-la solta o veículo recusado. Se ele continuasse bloqueado,
    /// dois pedidos que tentassem os mesmos veículos em ordens diferentes poderiam travar um ao outro.
    /// </summary>
    /// <returns>Nulo quando o veículo deixou de servir desde a recomendação.</returns>
    private async Task<AlocarAutomaticamenteResult?> TentarAsync(
        Guid cargaId,
        Recomendacao recomendacao,
        CancellationToken cancellationToken)
    {
        await using var transacao = await alocacoes.IniciarTransacaoAsync(cancellationToken);

        var carga = await alocacoes.BloquearCargaAsync(cargaId, cancellationToken);
        if (await alocacoes.ObterAtivaDaCargaAsync(carga.Id, cancellationToken) is { } existente)
        {
            return Repetir(existente);
        }

        var veiculo = await alocacoes.BloquearVeiculoAsync(recomendacao.VeiculoId, cancellationToken);
        if (!veiculo.PodeLevar(carga))
        {
            return null;
        }

        var alocacao = Domain.Alocacao.Reservar(carga, veiculo, relogio.GetUtcNow());

        alocacoes.Adicionar(alocacao);
        alocacoes.Publicar(new AlocacaoConfirmada(alocacao.Id, carga.Id, alocacao.Numero));
        await transacao.ConfirmarAsync(cancellationToken);

        return new AlocarAutomaticamenteResult(Responder(alocacao, recomendacao), Repetida: false);
    }

    private static AlocarAutomaticamenteResult Repetir(Domain.Alocacao existente) =>
        new(Responder(existente, recomendacao: null), Repetida: true);

    private static AlocarAutomaticamenteResponse Responder(Domain.Alocacao alocacao, Recomendacao? recomendacao) =>
        new(alocacao.Id, alocacao.CargaId, alocacao.VeiculoId, alocacao.Status, recomendacao);
}
