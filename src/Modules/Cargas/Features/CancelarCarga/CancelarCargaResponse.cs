using FreteHub.Cargas.Domain;

namespace FreteHub.Cargas.Features.CancelarCarga;

public sealed record CancelarCargaResponse(Guid Id, StatusDaCarga Status);
