using Mediator;

namespace FreteHub.Api.Features.EmitirToken;

public sealed record EmitirTokenCommand(string Login, string Senha) : ICommand<TokenEmitido?>;
