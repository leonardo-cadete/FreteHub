using FreteHub.Contracts.Eventos;
using FreteHub.Contracts.Eventos.Cargas;

namespace FreteHub.Alocacao.Domain;

/// <summary>
/// Acesso do domínio ao que participa de uma reserva. Os métodos Bloquear exigem uma transação aberta e seguram
/// o registro até o fim dela: quem chegar depois espera e lê o valor já atualizado.
/// A ordem é sempre a mesma, primeiro a carga e depois o veículo. É isso que impede dois pedidos de travarem um ao outro.
/// As alocações não têm bloqueio próprio: só são alteradas por quem já bloqueou a carga delas.
/// </summary>
public interface IRepositorioDeAlocacoes
{
    /// <summary>Começa do zero: o que foi lido antes é esquecido, e cada registro volta a ser lido depois de bloqueado.</summary>
    Task<ITransacao> IniciarTransacaoAsync(CancellationToken cancellationToken);

    /// <exception cref="FreteHub.Contracts.Comum.Erros.RecursoNaoEncontradoException">A carga não existe ou ainda não chegou à Alocação.</exception>
    Task<Carga> BloquearCargaAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>Para os eventos, que podem chegar antes de a carga ser conhecida aqui.</summary>
    Task<Carga> BloquearOuRegistrarCargaAsync(RetratoDaCarga retrato, CancellationToken cancellationToken);

    /// <summary>Bloqueia a carga da alocação e só então lê a alocação.</summary>
    /// <exception cref="FreteHub.Contracts.Comum.Erros.RecursoNaoEncontradoException">A alocação não existe.</exception>
    Task<Alocacao> BloquearCargaDaAlocacaoAsync(Guid alocacaoId, CancellationToken cancellationToken);

    /// <exception cref="FreteHub.Contracts.Comum.Erros.RecursoNaoEncontradoException">O veículo não existe ou ainda não chegou à Alocação.</exception>
    Task<Veiculo> BloquearVeiculoAsync(Guid id, CancellationToken cancellationToken);

    Task<Alocacao?> ObterAtivaDaCargaAsync(Guid cargaId, CancellationToken cancellationToken);

    void Adicionar(Alocacao alocacao);

    /// <summary>O evento é gravado na mesma transação da mudança.</summary>
    void Publicar(IEventoDeIntegracao evento);
}
