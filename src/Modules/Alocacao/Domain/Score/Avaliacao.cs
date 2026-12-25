namespace FreteHub.Alocacao.Domain.Score;

/// <summary>Resultado de um critério para um veículo.</summary>
/// <param name="Nota">De 0 a 100.</param>
/// <param name="Explicacao">Frase curta, para quem vai decidir.</param>
public sealed record Avaliacao(decimal Nota, string Explicacao);
