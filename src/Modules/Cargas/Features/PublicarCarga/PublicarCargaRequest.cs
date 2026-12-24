using FreteHub.Contracts.Eventos.Cargas;

namespace FreteHub.Cargas.Features.PublicarCarga;

public sealed record PublicarCargaRequest(
    LocalRequest Origem,
    LocalRequest Destino,
    decimal PesoKg,
    decimal VolumeM3,
    TipoDeCarga Tipo,
    JanelaDeColetaRequest JanelaDeColeta);
