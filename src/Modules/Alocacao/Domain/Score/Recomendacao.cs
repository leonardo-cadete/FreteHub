namespace FreteHub.Alocacao.Domain.Score;

/// <param name="Nota">Média das notas dos critérios, ponderada pelos pesos.</param>
public sealed record Recomendacao(Guid VeiculoId, decimal Nota, IReadOnlyList<NotaDoCriterio> Criterios, string Justificativa);
