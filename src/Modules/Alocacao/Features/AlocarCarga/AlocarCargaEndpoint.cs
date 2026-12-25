using FreteHub.Contracts.Comum.Autorizacao;
using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FreteHub.Alocacao.Features.AlocarCarga;

internal static class AlocarCargaEndpoint
{
    public static void MapAlocarCarga(this IEndpointRouteBuilder rotas) => rotas
        .MapPost("/", async (AlocarCargaRequest dados, ISender mediator, CancellationToken cancellationToken) =>
        {
            var resultado = await mediator.Send(new AlocarCargaCommand(dados.CargaId, dados.VeiculoId), cancellationToken);

            return resultado.Repetida
                ? Results.Ok(resultado.Alocacao)
                : Results.Created($"/alocacoes/{resultado.Alocacao.Id}", resultado.Alocacao);
        })
        .RequireAuthorization(Politicas.OperarAlocacoes)
        .WithSummary("Aloca uma carga a um veículo, reservando peso e volume")
        .WithDescription("Repetir a chamada devolve 200 com a alocação existente. Falta de capacidade ou carga já alocada a outro veículo devolve 409; veículo inativo ou incompatível, 422.")
        .Produces<AlocarCargaResponse>(StatusCodes.Status201Created)
        .Produces<AlocarCargaResponse>()
        .ProducesValidationProblem()
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict)
        .ProducesProblem(StatusCodes.Status422UnprocessableEntity);
}
