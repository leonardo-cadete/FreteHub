namespace FreteHub.Alocacao.Features.AlocarCarga;

/// <param name="Repetida">Verdadeiro quando a carga já estava alocada a este mesmo veículo.</param>
public sealed record AlocarCargaResult(AlocarCargaResponse Alocacao, bool Repetida);
