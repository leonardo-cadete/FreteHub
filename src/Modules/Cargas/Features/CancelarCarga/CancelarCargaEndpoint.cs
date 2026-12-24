using System.Security.Claims;
using FreteHub.Contracts.Comum.Autorizacao;
using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FreteHub.Cargas.Features.CancelarCarga;

internal static class CancelarCargaEndpoint
{
    public static void MapCancelarCarga(this IEndpointRouteBuilder rotas) => rotas
        .MapPost("/{id:guid}/cancelar", async (
            Guid id,
            ClaimsPrincipal usuario,
            ISender mediator,
            CancellationToken cancellationToken) =>
            Results.Ok(await mediator.Send(new CancelarCargaCommand(id, usuario.OrganizacaoId), cancellationToken)))
        .RequireAuthorization(Politicas.GerenciarCargas)
        .WithSummary("Cancela uma carga publicada ou alocada")
        .WithDescription("Se havia um veículo reservado, a capacidade dele é liberada em seguida. Cancelar de novo devolve 200 com o estado atual.")
        .Produces<CancelarCargaResponse>()
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict)
        .ProducesProblem(StatusCodes.Status422UnprocessableEntity);
}
