using System.Data;
using FreteHub.Alocacao.Domain;
using FreteHub.Alocacao.Domain.Score;
using FreteHub.Alocacao.Infra;
using FreteHub.Contracts.Comum.Erros;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace FreteHub.Alocacao.Features.RecomendarVeiculos;

public sealed class RecomendarVeiculosHandler(AlocacaoDbContext contexto, MotorDeRecomendacao motor)
    : IQueryHandler<RecomendarVeiculosQuery, RecomendarVeiculosResponse>
{
    public async ValueTask<RecomendarVeiculosResponse> Handle(RecomendarVeiculosQuery consulta, CancellationToken cancellationToken)
    {
        // Todas as leituras enxergam o banco no mesmo instante. Sem isso, as contagens poderiam não fechar entre si.
        await using var transacao = await contexto.Database.BeginTransactionAsync(IsolationLevel.RepeatableRead, cancellationToken);

        var carga = await contexto.Cargas.AsNoTracking().SingleOrDefaultAsync(c => c.Id == consulta.CargaId, cancellationToken)
            ?? throw new RecursoNaoEncontradoException("Carga", consulta.CargaId);
        carga.ExigirAberta();

        var veiculos = contexto.Veiculos.AsNoTracking();
        var analisados = await veiculos.CountAsync(cancellationToken);
        var restantes = analisados;
        var eliminados = new List<VeiculosEliminados>();

        foreach (var filtro in FiltroEliminatorio.Para(carga))
        {
            veiculos = veiculos.Where(filtro.Condicao);

            var aprovados = await veiculos.CountAsync(cancellationToken);
            eliminados.Add(new VeiculosEliminados(filtro.Motivo, restantes - aprovados));
            restantes = aprovados;
        }

        var recomendacoes = await motor.EscolherAsync(carga, veiculos.AsAsyncEnumerable(), consulta.Top, cancellationToken);

        return new RecomendarVeiculosResponse(carga.Id, analisados, eliminados, restantes, recomendacoes);
    }
}
