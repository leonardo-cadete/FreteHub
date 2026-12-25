using FreteHub.Alocacao.Domain;
using FreteHub.Contracts.Comum.Outbox;
using FreteHub.Contracts.Eventos.Cargas;
using Microsoft.EntityFrameworkCore;

namespace FreteHub.Alocacao.Infra;

public sealed class AlocacaoDbContext(DbContextOptions<AlocacaoDbContext> opcoes) : DbContext(opcoes)
{
    public const string Schema = "alocacao";

    public DbSet<Veiculo> Veiculos => Set<Veiculo>();
    public DbSet<Carga> Cargas => Set<Carga>();
    public DbSet<Domain.Alocacao> Alocacoes => Set<Domain.Alocacao>();
    public DbSet<MensagemOutbox> Outbox => Set<MensagemOutbox>();

    /// <summary>
    /// A cópia local da carga, criada agora se este for o primeiro evento dela a chegar.
    /// Os eventos trazem o mesmo retrato, então qualquer um serve para criá-la.
    /// </summary>
    public async Task<Carga> ObterOuRegistrarCargaAsync(RetratoDaCarga retrato, CancellationToken cancellationToken)
    {
        var carga = await Cargas.SingleOrDefaultAsync(c => c.Id == retrato.CargaId, cancellationToken);

        return carga ?? Cargas.Add(Carga.De(retrato)).Entity;
    }

    protected override void OnModelCreating(ModelBuilder modelo)
    {
        modelo.HasDefaultSchema(Schema);
        modelo.ApplyConfigurationsFromAssembly(typeof(AlocacaoDbContext).Assembly);
    }
}
