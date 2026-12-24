using FreteHub.Cargas.Domain;

namespace FreteHub.Cargas.Features.PublicarCarga;

public sealed record PublicarCargaResponse(Guid Id, StatusDaCarga Status);
