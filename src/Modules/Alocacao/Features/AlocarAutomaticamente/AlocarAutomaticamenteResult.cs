namespace FreteHub.Alocacao.Features.AlocarAutomaticamente;

/// <param name="Repetida">Verdadeiro quando a carga já estava alocada, a qualquer veículo.</param>
public sealed record AlocarAutomaticamenteResult(AlocarAutomaticamenteResponse Alocacao, bool Repetida);
