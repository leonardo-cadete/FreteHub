using FreteHub.Contracts.Eventos;

namespace FreteHub.Cargas.Domain;

/// <summary>Acesso do domínio às cargas. Toda gravação leva junto, na mesma transação, o evento que a anuncia.</summary>
public interface IRepositorioDeCargas
{
    /// <exception cref="FreteHub.Contracts.Comum.Erros.RecursoNaoEncontradoException">A carga não existe ou é de outro embarcador.</exception>
    Task<Carga> ObterAsync(Guid id, Guid embarcadorId, CancellationToken cancellationToken);

    Task<Carga?> ObterPelaChaveAsync(Guid embarcadorId, string chaveDeIdempotencia, CancellationToken cancellationToken);

    /// <returns>A carga gravada, ou a que outra requisição gravou antes com a mesma chave.</returns>
    Task<Carga> AdicionarAsync(Carga carga, IEventoDeIntegracao evento, CancellationToken cancellationToken);

    Task SalvarAsync(IEventoDeIntegracao evento, CancellationToken cancellationToken);
}
