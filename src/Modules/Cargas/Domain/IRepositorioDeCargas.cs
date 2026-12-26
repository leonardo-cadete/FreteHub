using FreteHub.Contracts.Eventos;

namespace FreteHub.Cargas.Domain;

/// <summary>Acesso do domínio às cargas. Toda gravação leva junto, na mesma transação, o evento que a anuncia.</summary>
public interface IRepositorioDeCargas
{
    /// <summary>
    /// Lê a carga, aplica a mudança e grava. Se outra requisição mudar a carga nesse meio-tempo, relê e aplica de novo.
    /// </summary>
    /// <param name="alterar">Devolve o evento da mudança, ou nulo quando não há o que mudar.</param>
    /// <exception cref="FreteHub.Contracts.Comum.Erros.RecursoNaoEncontradoException">A carga não existe ou é de outro embarcador.</exception>
    Task<Carga> AlterarAsync(
        Guid id,
        Guid embarcadorId,
        Func<Carga, IEventoDeIntegracao?> alterar,
        CancellationToken cancellationToken);

    Task<Carga?> ObterPelaChaveAsync(Guid embarcadorId, string chaveDeIdempotencia, CancellationToken cancellationToken);

    /// <returns>A carga gravada, ou a que outra requisição gravou antes com a mesma chave.</returns>
    Task<Carga> AdicionarAsync(Carga carga, IEventoDeIntegracao evento, CancellationToken cancellationToken);
}
