using FreteHub.Alocacao.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FreteHub.Alocacao.Infra;

internal sealed class VeiculoConfiguration : IEntityTypeConfiguration<Veiculo>
{
    public void Configure(EntityTypeBuilder<Veiculo> veiculo)
    {
        veiculo.Property(v => v.Id).ValueGeneratedNever();
        veiculo.Property(v => v.Tipo).HasConversion<string>().HasMaxLength(20);

        // Dois eventos do mesmo veículo processados ao mesmo tempo: o mais antigo não pode gravar por último.
        veiculo.Property(v => v.Versao).IsConcurrencyToken();

        veiculo.ComplexProperty(v => v.Capacidade, capacidade =>
        {
            capacidade.Property(c => c.PesoKg).HasColumnName("capacidade_peso_kg").HasPrecision(12, 3);
            capacidade.Property(c => c.VolumeM3).HasColumnName("capacidade_volume_m3").HasPrecision(12, 3);
        });
        veiculo.ComplexProperty(v => v.Reservado, reservado =>
        {
            reservado.Property(r => r.PesoKg).HasColumnName("reservado_peso_kg").HasPrecision(12, 3);
            reservado.Property(r => r.VolumeM3).HasColumnName("reservado_volume_m3").HasPrecision(12, 3);
        });
        veiculo.ComplexProperty(v => v.Posicao, posicao =>
        {
            posicao.Property(p => p.Latitude).HasColumnName("latitude");
            posicao.Property(p => p.Longitude).HasColumnName("longitude");
        });
    }
}
