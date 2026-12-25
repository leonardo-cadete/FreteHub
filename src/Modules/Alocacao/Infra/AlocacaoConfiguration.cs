using FreteHub.Alocacao.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FreteHub.Alocacao.Infra;

internal sealed class AlocacaoConfiguration : IEntityTypeConfiguration<Domain.Alocacao>
{
    public void Configure(EntityTypeBuilder<Domain.Alocacao> alocacao)
    {
        alocacao.Property(a => a.Id).ValueGeneratedNever();
        alocacao.Property(a => a.Status).HasConversion<string>().HasMaxLength(20);
        alocacao.ComplexProperty(a => a.Reservado, reservado =>
        {
            reservado.Property(r => r.PesoKg).HasColumnName("reservado_peso_kg").HasPrecision(12, 3);
            reservado.Property(r => r.VolumeM3).HasColumnName("reservado_volume_m3").HasPrecision(12, 3);
        });

        alocacao.HasOne<Carga>().WithMany().HasForeignKey(a => a.CargaId).OnDelete(DeleteBehavior.Restrict);
        alocacao.HasOne<Veiculo>().WithMany().HasForeignKey(a => a.VeiculoId).OnDelete(DeleteBehavior.Restrict);

        // Segunda barreira: mesmo com um defeito no código, o banco não aceita duas alocações ativas para a mesma carga.
        alocacao.HasIndex(a => a.CargaId)
            .IsUnique()
            .HasFilter($"status = '{nameof(StatusDaAlocacao.Ativa)}'")
            .HasDatabaseName("ux_alocacoes_ativa_por_carga");
    }
}
