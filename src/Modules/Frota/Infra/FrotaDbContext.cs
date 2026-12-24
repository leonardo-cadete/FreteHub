using FreteHub.Contracts.Comum.Erros;
using FreteHub.Contracts.Comum.Outbox;
using FreteHub.Frota.Domain;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace FreteHub.Frota.Infra;

public sealed class FrotaDbContext(DbContextOptions<FrotaDbContext> opcoes) : DbContext(opcoes)
{
    public const string Schema = "frota";

    public DbSet<Veiculo> Veiculos => Set<Veiculo>();
    public DbSet<MensagemOutbox> Outbox => Set<MensagemOutbox>();

    /// <exception cref="RecursoNaoEncontradoException">O veículo não existe ou é de outra transportadora.</exception>
    public async Task<Veiculo> ObterVeiculoDaTransportadoraAsync(Guid id, Guid transportadoraId, CancellationToken cancellationToken) =>
        await Veiculos.SingleOrDefaultAsync(
            veiculo => veiculo.Id == id && veiculo.TransportadoraId == transportadoraId,
            cancellationToken)
        ?? throw new RecursoNaoEncontradoException("Veículo", id);

    /// <summary>
    /// Salva e traduz a violação da placa única para erro de negócio. A unicidade é garantida só pelo índice:
    /// consultar antes não evitaria dois cadastros simultâneos.
    /// </summary>
    public async Task SalvarAsync(CancellationToken cancellationToken)
    {
        try
        {
            await SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException erro) when (erro.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation,
            ConstraintName: VeiculoConfiguration.IndiceDaPlaca
        })
        {
            throw new RegraDeNegocioException("Já existe um veículo com esta placa.");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelo)
    {
        modelo.HasDefaultSchema(Schema);
        modelo.ApplyConfigurationsFromAssembly(typeof(FrotaDbContext).Assembly);
    }
}
