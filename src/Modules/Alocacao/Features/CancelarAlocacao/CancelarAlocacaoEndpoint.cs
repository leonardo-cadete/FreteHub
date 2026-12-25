using FreteHub.Contracts.Comum.Autorizacao;
using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FreteHub.Alocacao.Features.CancelarAlocacao;

internal static class CancelarAlocacaoEndpoint
{
    public static void MapCancelarAlocacao(this IEndpointRouteBuilder rotas) => rotas
        .MapPost("/{id:guid}/cancelar", async (Guid id, ISender mediator, CancellationToken cancellationToken) =>
            Results.Ok(await mediator.Send(new CancelarAlocacaoCommand(id), cancellationToken)))
        .RequireAuthorization(Politicas.OperarAlocacoes)
        .WithSummary("Cancela uma alocação e libera a capacidade do veículo")
        .WithDescription("A carga volta a ficar disponível para ser alocada. Cancelar de novo devolve 200 com o estado atual.")
        .Produces<CancelarAlocacaoResponse>()
        .ProducesProblem(StatusCodes.Status404NotFound)
        .ProducesProblem(StatusCodes.Status422UnprocessableEntity);
}
