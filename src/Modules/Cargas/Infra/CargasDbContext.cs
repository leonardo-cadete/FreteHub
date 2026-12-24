using FreteHub.Cargas.Domain;
using FreteHub.Contracts.Comum.Outbox;
using Microsoft.EntityFrameworkCore;

namespace FreteHub.Cargas.Infra;

public sealed class CargasDbContext(DbContextOptions<CargasDbContext> opcoes) : DbContext(opcoes)
{
    public const string Schema = "cargas";

    public DbSet<Carga> Cargas => Set<Carga>();
    public DbSet<MensagemOutbox> Outbox => Set<MensagemOutbox>();

    protected override void OnModelCreating(ModelBuilder modelo)
    {
        modelo.HasDefaultSchema(Schema);
        modelo.ApplyConfigurationsFromAssembly(typeof(CargasDbContext).Assembly);
    }
}
