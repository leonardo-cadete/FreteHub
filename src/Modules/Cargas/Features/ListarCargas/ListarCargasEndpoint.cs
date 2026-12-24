using System.Security.Claims;
using FreteHub.Contracts.Comum;
using FreteHub.Contracts.Comum.Autorizacao;
using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FreteHub.Cargas.Features.ListarCargas;

internal static class ListarCargasEndpoint
{
    public static void MapListarCargas(this IEndpointRouteBuilder rotas) => rotas
        .MapGet("/", async (
            [AsParameters] ListarCargasRequest filtro,
            ClaimsPrincipal usuario,
            ISender mediator,
            CancellationToken cancellationToken) =>
            Results.Ok(await mediator.Send(new ListarCargasQuery(filtro, usuario.RestritoAoDono), cancellationToken)))
        .RequireAuthorization(Politicas.ConsultarCargas)
        .WithSummary("Lista cargas, das mais recentes para as mais antigas")
        .WithDescription("O embarcador vê apenas as próprias cargas. O período (de, ate) se refere à criação da carga.")
        .Produces<ResultadoPaginado<CargaListada>>()
        .ProducesValidationProblem();
}
