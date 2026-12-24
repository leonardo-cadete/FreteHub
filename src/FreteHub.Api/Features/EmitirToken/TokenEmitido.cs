namespace FreteHub.Api.Features.EmitirToken;

public sealed record TokenEmitido(string AccessToken, string Tipo, DateTimeOffset ExpiraEm);
