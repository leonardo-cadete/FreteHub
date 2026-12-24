using FreteHub.Alocacao.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FreteHub.Alocacao.Infra;

internal sealed class CargaConfiguration : IEntityTypeConfiguration<Carga>
{
    public void Configure(EntityTypeBuilder<Carga> carga)
    {
        carga.Property(c => c.Id).ValueGeneratedNever();
        carga.Property(c => c.Tipo).HasConversion<string>().HasMaxLength(20);

        carga.ComplexProperty(c => c.Medida, medida =>
        {
            medida.Property(m => m.PesoKg).HasColumnName("peso_kg").HasPrecision(12, 3);
            medida.Property(m => m.VolumeM3).HasColumnName("volume_m3").HasPrecision(12, 3);
        });
        carga.ComplexProperty(c => c.Origem, origem =>
        {
            origem.Property(o => o.Latitude).HasColumnName("origem_latitude");
            origem.Property(o => o.Longitude).HasColumnName("origem_longitude");
        });
    }
}
