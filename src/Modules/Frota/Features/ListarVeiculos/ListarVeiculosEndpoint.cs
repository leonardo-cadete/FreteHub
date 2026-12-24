using System.Security.Claims;
using FreteHub.Contracts.Comum;
using FreteHub.Contracts.Comum.Autorizacao;
using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FreteHub.Frota.Features.ListarVeiculos;

internal static class ListarVeiculosEndpoint
{
    public static void MapListarVeiculos(this IEndpointRouteBuilder rotas) => rotas
        .MapGet("/", async (
            [AsParameters] ListarVeiculosRequest filtro,
            ClaimsPrincipal usuario,
            ISender mediator,
            CancellationToken cancellationToken) =>
            Results.Ok(await mediator.Send(new ListarVeiculosQuery(filtro, usuario.RestritoAoDono), cancellationToken)))
        .RequireAuthorization(Politicas.ConsultarFrota)
        .WithSummary("Lista veículos em ordem de placa")
        .WithDescription("A transportadora vê apenas os próprios veículos.")
        .Produces<ResultadoPaginado<VeiculoListado>>()
        .ProducesValidationProblem();
}
