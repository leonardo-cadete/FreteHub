using FreteHub.Contracts.Eventos.Frota;

namespace FreteHub.Frota.Features.AlterarVeiculo;

public sealed record AlterarVeiculoRequest(
    string Placa,
    TipoDeVeiculo Tipo,
    decimal CapacidadePesoKg,
    decimal CapacidadeVolumeM3,
    double? Latitude,
    double? Longitude);
