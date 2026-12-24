using FreteHub.Contracts.Eventos.Frota;
using FreteHub.Frota.Domain;

namespace FreteHub.Frota.Features.ObterVeiculo;

public sealed record ObterVeiculoResponse(
    Guid Id,
    Guid TransportadoraId,
    string Placa,
    TipoDeVeiculo Tipo,
    decimal CapacidadePesoKg,
    decimal CapacidadeVolumeM3,
    double Latitude,
    double Longitude,
    StatusDoVeiculo Status);
