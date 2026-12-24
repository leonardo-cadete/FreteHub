using System.Security.Claims;
using FreteHub.Contracts.Comum.Autorizacao;
using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FreteHub.Frota.Features.CadastrarVeiculo;

internal static class CadastrarVeiculoEndpoint
{
    public static void MapCadastrarVeiculo(this IEndpointRouteBuilder rotas) => rotas
        .MapPost("/", async (
            CadastrarVeiculoRequest dados,
            ClaimsPrincipal usuario,
            ISender mediator,
            CancellationToken cancellationToken) =>
        {
            var veiculo = await mediator.Send(new CadastrarVeiculoCommand(usuario.OrganizacaoId, dados), cancellationToken);

            return Results.Created($"/frota/veiculos/{veiculo.Id}", veiculo);
        })
        .RequireAuthorization(Politicas.GerenciarFrota)
        .WithSummary("Cadastra um veículo da transportadora")
        .Produces<CadastrarVeiculoResponse>(StatusCodes.Status201Created)
        .ProducesValidationProblem()
        .ProducesProblem(StatusCodes.Status422UnprocessableEntity);
}
