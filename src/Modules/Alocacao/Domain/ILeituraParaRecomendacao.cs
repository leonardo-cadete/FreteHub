using FreteHub.Alocacao.Domain.Score;

namespace FreteHub.Alocacao.Domain;

/// <summary>O que a recomendação precisa ler. Só consulta: nada fica bloqueado, e o que é lido não volta a ser gravado.</summary>
public interface ILeituraParaRecomendacao
{
    /// <summary>Até o descarte, todas as leituras enxergam os dados no mesmo instante, mesmo que alguém aloque enquanto isso.</summary>
    Task<IAsyncDisposable> FixarInstanteAsync(CancellationToken cancellationToken);

    /// <exception cref="FreteHub.Contracts.Comum.Erros.RecursoNaoEncontradoException">A carga não existe ou ainda não chegou à Alocação.</exception>
    Task<Carga> ObterCargaAsync(Guid id, CancellationToken cancellationToken);

    /// <summary>Quantos veículos passam por todos os filtros. Sem filtro nenhum, é a frota inteira.</summary>
    Task<int> ContarVeiculosAsync(IEnumerable<FiltroEliminatorio> filtros, CancellationToken cancellationToken);

    /// <summary>Os veículos que passam por todos os filtros, lidos um a um.</summary>
    IAsyncEnumerable<Candidato> LerCandidatos(IEnumerable<FiltroEliminatorio> filtros);
}
