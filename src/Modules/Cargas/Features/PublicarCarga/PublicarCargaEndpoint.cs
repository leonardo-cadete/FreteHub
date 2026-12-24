using System.Security.Claims;
using FreteHub.Contracts.Comum.Autorizacao;
using Mediator;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FreteHub.Cargas.Features.PublicarCarga;

internal static class PublicarCargaEndpoint
{
    public static void MapPublicarCarga(this IEndpointRouteBuilder rotas) => rotas
        .MapPost("/", async (
            [AsParameters] CabecalhoDeIdempotencia cabecalho,
            PublicarCargaRequest dados,
            ClaimsPrincipal usuario,
            ISender mediator,
            CancellationToken cancellationToken) =>
        {
            var comando = new PublicarCargaCommand(usuario.OrganizacaoId, cabecalho.IdempotencyKey, dados);
            var resultado = await mediator.Send(comando, cancellationToken);

            return resultado.Repetida
                ? Results.Ok(resultado.Carga)
                : Results.Created($"/cargas/{resultado.Carga.Id}", resultado.Carga);
        })
        .RequireAuthorization(Politicas.GerenciarCargas)
        .WithSummary("Publica uma carga")
        .WithDescription("Exige o cabeçalho Idempotency-Key. Repetir a chamada devolve 200 com a carga já criada; usar a mesma chave com outro conteúdo devolve 409.")
        .Produces<PublicarCargaResponse>(StatusCodes.Status201Created)
        .Produces<PublicarCargaResponse>()
        .ProducesValidationProblem()
        .ProducesProblem(StatusCodes.Status409Conflict)
        .ProducesProblem(StatusCodes.Status422UnprocessableEntity);
}
