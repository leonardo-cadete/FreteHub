using FreteHub.Cargas.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FreteHub.Cargas.Infra;

internal sealed class CargaConfiguration : IEntityTypeConfiguration<Carga>
{
    public const string IndiceDaChaveDeIdempotencia = "ux_cargas_chave_de_idempotencia";

    public void Configure(EntityTypeBuilder<Carga> carga)
    {
        carga.Property(c => c.Id).ValueGeneratedNever();
        carga.Property(c => c.Tipo).HasConversion<string>().HasMaxLength(20);
        carga.Property(c => c.Status).HasConversion<string>().HasMaxLength(20);

        carga.ComplexProperty(c => c.Origem, local => MapearLocal(local, "origem"));
        carga.ComplexProperty(c => c.Destino, local => MapearLocal(local, "destino"));
        carga.ComplexProperty(c => c.Peso).Property(peso => peso.Kg).HasColumnName("peso_kg").HasPrecision(12, 3);
        carga.ComplexProperty(c => c.Volume).Property(volume => volume.M3).HasColumnName("volume_m3").HasPrecision(12, 3);
        carga.ComplexProperty(c => c.Janela, janela =>
        {
            janela.Property(j => j.Inicio).HasColumnName("janela_inicio");
            janela.Property(j => j.Fim).HasColumnName("janela_fim");
        });
        carga.Property(c => c.ChaveDeIdempotencia).HasMaxLength(200);
        carga.Property(c => c.ResumoDoPedido).HasMaxLength(64);

        // Coluna interna do Postgres, que muda a cada gravação. Impede que um comando do embarcador
        // e um aviso da Alocação, simultâneos, apaguem um ao outro.
        carga.Property<uint>("xmin").HasColumnName("xmin").IsRowVersion();

        carga.HasIndex(c => new { c.EmbarcadorId, c.ChaveDeIdempotencia }).IsUnique().HasDatabaseName(IndiceDaChaveDeIdempotencia);

        // Listagens em ordem de criação: o embarcador vê as próprias cargas; o operador vê todas ou filtra por status.
        carga.HasIndex(c => new { c.EmbarcadorId, c.CriadaEm, c.Id });
        carga.HasIndex(c => new { c.Status, c.CriadaEm, c.Id });
        carga.HasIndex(c => new { c.CriadaEm, c.Id });
    }

    private static void MapearLocal(ComplexPropertyBuilder<Local> local, string prefixo)
    {
        local.Property(l => l.Cidade).HasColumnName($"{prefixo}_cidade").HasMaxLength(100);
        local.ComplexProperty(l => l.Coordenada, coordenada =>
        {
            coordenada.Property(c => c.Latitude).HasColumnName($"{prefixo}_latitude");
            coordenada.Property(c => c.Longitude).HasColumnName($"{prefixo}_longitude");
        });
    }
}
