using FreteHub.Frota.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FreteHub.Frota.Infra;

internal sealed class VeiculoConfiguration : IEntityTypeConfiguration<Veiculo>
{
    public const string IndiceDaPlaca = "ux_veiculos_placa";

    public void Configure(EntityTypeBuilder<Veiculo> veiculo)
    {
        veiculo.Property(v => v.Id).ValueGeneratedNever();
        veiculo.Property(v => v.Placa).HasMaxLength(8);
        veiculo.Property(v => v.Tipo).HasConversion<string>().HasMaxLength(20);
        veiculo.Property(v => v.Status).HasConversion<string>().HasMaxLength(10);
        veiculo.Property(v => v.CapacidadePesoKg).HasPrecision(12, 3);
        veiculo.Property(v => v.CapacidadeVolumeM3).HasPrecision(12, 3);
        veiculo.Property(v => v.Versao).IsConcurrencyToken();

        veiculo.HasIndex(v => v.Placa).IsUnique().HasDatabaseName(IndiceDaPlaca);

        // Listagens: a transportadora vê os próprios veículos; o operador filtra por status, tipo ou ambos. Todas ordenam por placa.
        veiculo.HasIndex(v => new { v.TransportadoraId, v.Placa });
        veiculo.HasIndex(v => new { v.Status, v.Tipo, v.Placa });
        veiculo.HasIndex(v => new { v.Tipo, v.Placa });
    }
}
