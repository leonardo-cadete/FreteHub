using FreteHub.Contracts.Eventos.Frota;

namespace FreteHub.Frota.Domain;

/// <summary>
/// Cadastro de um veículo. Anêmico por escolha: a Frota só guarda e divulga dados.
/// As regras sobre capacidade ocupada pertencem à Alocação.
/// </summary>
public sealed class Veiculo
{
    public Guid Id { get; init; }
    public Guid TransportadoraId { get; init; }
    public required string Placa { get; set; }
    public TipoDeVeiculo Tipo { get; set; }
    public decimal CapacidadePesoKg { get; set; }
    public decimal CapacidadeVolumeM3 { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public StatusDoVeiculo Status { get; set; }

    /// <summary>Cresce a cada mudança. Ordena os eventos do veículo e impede que duas alterações simultâneas se sobreponham.</summary>
    public int Versao { get; set; }

    public RetratoDoVeiculo Retratar() => new(
        Id,
        Versao,
        Tipo,
        CapacidadePesoKg,
        CapacidadeVolumeM3,
        Latitude,
        Longitude,
        Ativo: Status == StatusDoVeiculo.Ativo);
}
