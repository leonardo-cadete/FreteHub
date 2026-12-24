using FreteHub.Contracts.Eventos.Frota;

namespace FreteHub.Frota.Features.CadastrarVeiculo;

public sealed record CadastrarVeiculoRequest(
    string Placa,
    TipoDeVeiculo Tipo,
    decimal CapacidadePesoKg,
    decimal CapacidadeVolumeM3,
    double? Latitude,
    double? Longitude);
