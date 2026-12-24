using FreteHub.Contracts.Eventos.Frota;
using FreteHub.Frota.Domain;

namespace FreteHub.Frota.Features.ListarVeiculos;

public sealed record VeiculoListado(
    Guid Id,
    Guid TransportadoraId,
    string Placa,
    TipoDeVeiculo Tipo,
    decimal CapacidadePesoKg,
    decimal CapacidadeVolumeM3,
    StatusDoVeiculo Status);
