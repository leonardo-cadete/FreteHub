namespace FreteHub.Contracts.Eventos.Frota;

/// <summary>
/// Estado completo do veículo no momento do evento. Quem consome não depende de ter visto os eventos anteriores:
/// basta aplicar o retrato de maior <see cref="Versao"/>.
/// </summary>
public sealed record RetratoDoVeiculo(
    Guid VeiculoId,
    int Versao,
    TipoDeVeiculo Tipo,
    decimal CapacidadePesoKg,
    decimal CapacidadeVolumeM3,
    double Latitude,
    double Longitude,
    bool Ativo);
