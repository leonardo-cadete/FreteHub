using FreteHub.Cargas.Domain;
using FreteHub.Contracts.Comum.Erros;
using FreteHub.Contracts.Comum.Outbox;
using FreteHub.Contracts.Eventos;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace FreteHub.Cargas.Infra;

internal sealed class RepositorioDeCargas(CargasDbContext contexto, TimeProvider relogio) : IRepositorioDeCargas
{
    public async Task<Carga> ObterAsync(Guid id, Guid embarcadorId, CancellationToken cancellationToken) =>
        await contexto.Cargas.SingleOrDefaultAsync(
            carga => carga.Id == id && carga.EmbarcadorId == embarcadorId,
            cancellationToken)
        ?? throw new RecursoNaoEncontradoException("Carga", id);

    public Task<Carga?> ObterPelaChaveAsync(Guid embarcadorId, string chaveDeIdempotencia, CancellationToken cancellationToken) =>
        contexto.Cargas.SingleOrDefaultAsync(
            carga => carga.EmbarcadorId == embarcadorId && carga.ChaveDeIdempotencia == chaveDeIdempotencia,
            cancellationToken);

    public async Task<Carga> AdicionarAsync(Carga carga, IEventoDeIntegracao evento, CancellationToken cancellationToken)
    {
        contexto.Cargas.Add(carga);

        try
        {
            await SalvarAsync(evento, cancellationToken);
            return carga;
        }
        catch (DbUpdateException erro) when (erro.InnerException is PostgresException
        {
            SqlState: PostgresErrorCodes.UniqueViolation,
            ConstraintName: CargaConfiguration.IndiceDaChaveDeIdempotencia
        })
        {
            // Duas requisições iguais ao mesmo tempo: a outra gravou primeiro, e nada desta ficou no banco.
            contexto.ChangeTracker.Clear();

            return (await ObterPelaChaveAsync(carga.EmbarcadorId, carga.ChaveDeIdempotencia, cancellationToken))!;
        }
    }

    public Task SalvarAsync(IEventoDeIntegracao evento, CancellationToken cancellationToken)
    {
        contexto.Outbox.Add(MensagemOutbox.De(evento, relogio.GetUtcNow()));

        return contexto.SaveChangesAsync(cancellationToken);
    }
}
