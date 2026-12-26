using FreteHub.Alocacao.Domain;
using FreteHub.Contracts.Comum.Erros;
using FreteHub.Contracts.Comum.Outbox;
using FreteHub.Contracts.Eventos;
using FreteHub.Contracts.Eventos.Cargas;
using Microsoft.EntityFrameworkCore;

namespace FreteHub.Alocacao.Infra;

/// <summary>
/// O bloqueio e a leitura são dois comandos porque o FromSql do EF não reconhece as colunas dos objetos de valor.
/// A leitura vem depois do bloqueio e, no nível de isolamento padrão do Postgres, enxerga o que o pedido anterior gravou.
/// </summary>
internal sealed class RepositorioDeAlocacoes(AlocacaoDbContext contexto, TimeProvider relogio) : IRepositorioDeAlocacoes
{
    public async Task<ITransacao> IniciarTransacaoAsync(CancellationToken cancellationToken)
    {
        // O EF devolveria o objeto que já tem em memória, com valores de antes do bloqueio.
        contexto.ChangeTracker.Clear();

        return new Transacao(contexto, await contexto.Database.BeginTransactionAsync(cancellationToken));
    }

    public async Task<Carga> BloquearCargaAsync(Guid id, CancellationToken cancellationToken)
    {
        await contexto.Database.ExecuteSqlAsync($"SELECT 1 FROM alocacao.cargas WHERE id = {id} FOR UPDATE", cancellationToken);

        return await contexto.Cargas.SingleOrDefaultAsync(carga => carga.Id == id, cancellationToken)
            ?? throw new RecursoNaoEncontradoException("Carga", id);
    }

    public async Task<Carga> BloquearOuRegistrarCargaAsync(RetratoDaCarga retrato, CancellationToken cancellationToken)
    {
        await contexto.Database.ExecuteSqlAsync($"SELECT 1 FROM alocacao.cargas WHERE id = {retrato.CargaId} FOR UPDATE", cancellationToken);

        return await contexto.ObterOuRegistrarCargaAsync(retrato, cancellationToken);
    }

    public async Task<Domain.Alocacao> BloquearCargaDaAlocacaoAsync(Guid alocacaoId, CancellationToken cancellationToken)
    {
        await contexto.Database.ExecuteSqlAsync(
            $"SELECT 1 FROM alocacao.cargas WHERE id = (SELECT carga_id FROM alocacao.alocacoes WHERE id = {alocacaoId}) FOR UPDATE",
            cancellationToken);

        return await contexto.Alocacoes.SingleOrDefaultAsync(alocacao => alocacao.Id == alocacaoId, cancellationToken)
            ?? throw new RecursoNaoEncontradoException("Alocação", alocacaoId);
    }

    public async Task<Veiculo> BloquearVeiculoAsync(Guid id, CancellationToken cancellationToken)
    {
        await contexto.Database.ExecuteSqlAsync($"SELECT 1 FROM alocacao.veiculos WHERE id = {id} FOR UPDATE", cancellationToken);

        return await contexto.Veiculos.SingleOrDefaultAsync(veiculo => veiculo.Id == id, cancellationToken)
            ?? throw new RecursoNaoEncontradoException("Veículo", id);
    }

    public Task<Domain.Alocacao?> ObterAtivaDaCargaAsync(Guid cargaId, CancellationToken cancellationToken) =>
        contexto.Alocacoes.SingleOrDefaultAsync(
            alocacao => alocacao.CargaId == cargaId && alocacao.Status == StatusDaAlocacao.Ativa,
            cancellationToken);

    public void Adicionar(Domain.Alocacao alocacao) => contexto.Alocacoes.Add(alocacao);

    public void Publicar(IEventoDeIntegracao evento) => contexto.Outbox.Add(MensagemOutbox.De(evento, relogio.GetUtcNow()));
}
