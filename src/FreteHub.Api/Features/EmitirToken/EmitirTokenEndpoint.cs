using Mediator;

namespace FreteHub.Api.Features.EmitirToken;

public static class EmitirTokenEndpoint
{
    public static void MapEmitirToken(this IEndpointRouteBuilder rotas) => rotas
        .MapPost("/auth/token", async (EmitirTokenCommand comando, ISender mediator, CancellationToken cancellationToken) =>
            await mediator.Send(comando, cancellationToken) is { } token
                ? Results.Ok(token)
                : Results.Problem(statusCode: StatusCodes.Status401Unauthorized, title: "Login ou senha inválidos"))
        .AllowAnonymous()
        .WithTags("Autenticação")
        .WithSummary("Emite o token de acesso de um usuário")
        .Produces<TokenEmitido>()
        .ProducesProblem(StatusCodes.Status401Unauthorized);
}
