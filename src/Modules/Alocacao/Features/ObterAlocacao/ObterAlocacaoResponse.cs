using FreteHub.Alocacao.Domain;

namespace FreteHub.Alocacao.Features.ObterAlocacao;

public sealed record ObterAlocacaoResponse(
    Guid Id,
    Guid CargaId,
    Guid VeiculoId,
    decimal PesoKg,
    decimal VolumeM3,
    StatusDaAlocacao Status,
    DateTimeOffset CriadaEm,
    DateTimeOffset? FinalizadaEm);
