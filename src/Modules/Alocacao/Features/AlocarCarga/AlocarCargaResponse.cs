using FreteHub.Alocacao.Domain;

namespace FreteHub.Alocacao.Features.AlocarCarga;

public sealed record AlocarCargaResponse(Guid Id, Guid CargaId, Guid VeiculoId, StatusDaAlocacao Status);
