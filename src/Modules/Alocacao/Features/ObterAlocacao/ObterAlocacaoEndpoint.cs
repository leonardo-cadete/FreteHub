using FreteHub.Contracts.Comum.Autorizacao;
using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FreteHub.Alocacao.Features.ObterAlocacao;

internal static class ObterAlocacaoEndpoint
{
    public static void MapObterAlocacao(this IEndpointRouteBuilder rotas) => rotas
        .MapGet("/{id:guid}", async (Guid id, ISender mediator, CancellationToken cancellationToken) =>
            Results.Ok(await mediator.Send(new ObterAlocacaoQuery(id), cancellationToken)))
        .RequireAuthorization(Politicas.OperarAlocacoes)
        .WithSummary("Obtém uma alocação")
        .Produces<ObterAlocacaoResponse>()
        .ProducesProblem(StatusCodes.Status404NotFound);
}
