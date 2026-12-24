namespace FreteHub.Contracts.Comum.Erros;

/// <summary>
/// O recurso não existe ou pertence a outro dono. Os dois casos são indistinguíveis de propósito,
/// para não revelar a existência de dados alheios.
/// </summary>
public sealed class RecursoNaoEncontradoException(string recurso, Guid id)
    : Exception($"{recurso} {id} não foi encontrado(a).");
