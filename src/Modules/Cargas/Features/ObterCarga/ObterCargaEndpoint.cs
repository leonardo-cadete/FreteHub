using System.Security.Claims;
using FreteHub.Contracts.Comum.Autorizacao;
using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FreteHub.Cargas.Features.ObterCarga;

internal static class ObterCargaEndpoint
{
    public static void MapObterCarga(this IEndpointRouteBuilder rotas) => rotas
        .MapGet("/{id:guid}", async (
            Guid id,
            ClaimsPrincipal usuario,
            ISender mediator,
            CancellationToken cancellationToken) =>
            Results.Ok(await mediator.Send(new ObterCargaQuery(id, usuario.RestritoAoDono), cancellationToken)))
        .RequireAuthorization(Politicas.ConsultarCargas)
        .WithSummary("Obtém uma carga")
        .Produces<ObterCargaResponse>()
        .ProducesProblem(StatusCodes.Status404NotFound);
}
