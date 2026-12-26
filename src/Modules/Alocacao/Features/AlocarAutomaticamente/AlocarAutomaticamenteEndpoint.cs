using FreteHub.Contracts.Comum.Autorizacao;
using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FreteHub.Alocacao.Features.AlocarAutomaticamente;

internal static class AlocarAutomaticamenteEndpoint
{
    public static void MapAlocarAutomaticamente(this IEndpointRouteBuilder rotas) => rotas
        .MapPost("/automatica", async (AlocarAutomaticamenteRequest dados, ISender mediator, CancellationToken cancellationToken) =>
        {
            var resultado = await mediator.Send(new AlocarAutomaticamenteCommand(dados.CargaId), cancellationToken);

            return resultado.Repetida
                ? Results.Ok(resultado.Alocacao)
                : Results.Created($"/alocacoes/{resultado.Alocacao.Id}", resultado.Alocacao);
        })
        .RequireAuthorization(Politicas.OperarAlocacoes)
        .WithSummary("Aloca uma carga ao melhor veículo disponível")
        .WithDescription("Tenta até três veículos, do mais recomendado para o menos. Uma carga já alocada devolve 200 com a alocação existente, qualquer que seja o veículo. Sem veículo disponível, devolve 409.")
        .Produces<AlocarAutomaticamenteResponse>(StatusCodes.Status201Created)
        .Produces<AlocarAutomaticamenteResponse>()
        .ProducesValidationProblem()
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status409Conflict)
        .ProducesProblem(StatusCodes.Status422UnprocessableEntity);
}
