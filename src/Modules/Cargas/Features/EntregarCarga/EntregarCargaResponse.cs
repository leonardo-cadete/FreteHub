using FreteHub.Cargas.Domain;

namespace FreteHub.Cargas.Features.EntregarCarga;

public sealed record EntregarCargaResponse(Guid Id, StatusDaCarga Status);
