using System.Security.Claims;
using FreteHub.Contracts.Comum.Autorizacao;
using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FreteHub.Cargas.Features.EntregarCarga;

internal static class EntregarCargaEndpoint
{
    public static void MapEntregarCarga(this IEndpointRouteBuilder rotas) => rotas
        .MapPost("/{id:guid}/entregar", async (
            Guid id,
            ClaimsPrincipal usuario,
            ISender mediator,
            CancellationToken cancellationToken) =>
            Results.Ok(await mediator.Send(new EntregarCargaCommand(id, usuario.OrganizacaoId), cancellationToken)))
        .RequireAuthorization(Politicas.GerenciarCargas)
        .WithSummary("Marca uma carga alocada como entregue")
        .WithDescription("A capacidade do veículo é liberada em seguida. Entregar de novo devolve 200 com o estado atual.")
        .Produces<EntregarCargaResponse>()
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict)
        .ProducesProblem(StatusCodes.Status422UnprocessableEntity);
}
