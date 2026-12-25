using FreteHub.Contracts.Comum.Autorizacao;
using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FreteHub.Alocacao.Features.RecomendarVeiculos;

internal static class RecomendarVeiculosEndpoint
{
    public static void MapRecomendarVeiculos(this IEndpointRouteBuilder rotas) => rotas
        .MapGet("/recomendacoes", async (
            [AsParameters] RecomendarVeiculosRequest filtro,
            ISender mediator,
            CancellationToken cancellationToken) =>
            Results.Ok(await mediator.Send(new RecomendarVeiculosQuery(filtro.CargaId, filtro.Top), cancellationToken)))
        .RequireAuthorization(Politicas.OperarAlocacoes)
        .WithSummary("Recomenda os melhores veículos para uma carga")
        .WithDescription("Elimina os veículos que não podem levar a carga e dá nota de 0 a 100 aos demais. A recomendação não reserva nada: a disponibilidade é conferida de novo ao alocar.")
        .Produces<RecomendarVeiculosResponse>()
        .ProducesValidationProblem()
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status422UnprocessableEntity);
}
