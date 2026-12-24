using System.Security.Claims;
using FreteHub.Contracts.Comum.Autorizacao;
using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FreteHub.Frota.Features.ObterVeiculo;

internal static class ObterVeiculoEndpoint
{
    public static void MapObterVeiculo(this IEndpointRouteBuilder rotas) => rotas
        .MapGet("/{id:guid}", async (
            Guid id,
            ClaimsPrincipal usuario,
            ISender mediator,
            CancellationToken cancellationToken) =>
            Results.Ok(await mediator.Send(new ObterVeiculoQuery(id, usuario.RestritoAoDono), cancellationToken)))
        .RequireAuthorization(Politicas.ConsultarFrota)
        .WithSummary("Obtém um veículo")
        .Produces<ObterVeiculoResponse>()
        .ProducesProblem(StatusCodes.Status404NotFound);
}
