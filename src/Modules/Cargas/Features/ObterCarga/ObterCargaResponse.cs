using FreteHub.Cargas.Domain;
using FreteHub.Contracts.Eventos.Cargas;

namespace FreteHub.Cargas.Features.ObterCarga;

public sealed record ObterCargaResponse(
    Guid Id,
    Guid EmbarcadorId,
    DateTimeOffset CriadaEm,
    LocalResponse Origem,
    LocalResponse Destino,
    decimal PesoKg,
    decimal VolumeM3,
    TipoDeCarga Tipo,
    JanelaDeColetaResponse JanelaDeColeta,
    StatusDaCarga Status,
    Guid? AlocacaoId);
