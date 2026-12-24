using Mediator;

namespace FreteHub.Api.Features.EmitirToken;

public sealed record EmitirTokenCommand(string Login, string Senha) : ICommand<TokenEmitido?>;

public sealed record TokenEmitido(string AccessToken, string Tipo, DateTimeOffset ExpiraEm);
