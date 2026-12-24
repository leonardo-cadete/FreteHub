using FreteHub.Cargas.Domain;
using FreteHub.Contracts.Eventos.Cargas;

namespace FreteHub.Cargas.Features.ListarCargas;

public sealed record CargaListada(
    Guid Id,
    Guid EmbarcadorId,
    DateTimeOffset CriadaEm,
    string CidadeDeOrigem,
    string CidadeDeDestino,
    decimal PesoKg,
    decimal VolumeM3,
    TipoDeCarga Tipo,
    StatusDaCarga Status);
