using System.Security.Claims;
using FreteHub.Contracts.Comum.Autorizacao;
using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FreteHub.Frota.Features.InativarVeiculo;

internal static class InativarVeiculoEndpoint
{
    public static void MapInativarVeiculo(this IEndpointRouteBuilder rotas) => rotas
        .MapPost("/{id:guid}/inativar", async (
            Guid id,
            ClaimsPrincipal usuario,
            ISender mediator,
            CancellationToken cancellationToken) =>
        {
            await mediator.Send(new InativarVeiculoCommand(id, usuario.OrganizacaoId), cancellationToken);

            return Results.NoContent();
        })
        .RequireAuthorization(Politicas.GerenciarFrota)
        .WithSummary("Inativa um veículo")
        .WithDescription("O veículo deixa de receber cargas. As alocações que já estão ativas continuam. Repetir a chamada não tem efeito.")
        .Produces(StatusCodes.Status204NoContent)
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict);
}
