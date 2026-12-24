using System.Security.Claims;
using FreteHub.Contracts.Comum.Autorizacao;
using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FreteHub.Frota.Features.AlterarVeiculo;

internal static class AlterarVeiculoEndpoint
{
    public static void MapAlterarVeiculo(this IEndpointRouteBuilder rotas) => rotas
        .MapPut("/{id:guid}", async (
            Guid id,
            AlterarVeiculoRequest dados,
            ClaimsPrincipal usuario,
            ISender mediator,
            CancellationToken cancellationToken) =>
        {
            await mediator.Send(new AlterarVeiculoCommand(id, usuario.OrganizacaoId, dados), cancellationToken);

            return Results.NoContent();
        })
        .RequireAuthorization(Politicas.GerenciarFrota)
        .WithSummary("Altera os dados de um veículo ativo")
        .Produces(StatusCodes.Status204NoContent)
        .ProducesValidationProblem()
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict)
        .ProducesProblem(StatusCodes.Status422UnprocessableEntity);
}
