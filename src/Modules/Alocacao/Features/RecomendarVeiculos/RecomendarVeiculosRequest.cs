namespace FreteHub.Alocacao.Features.RecomendarVeiculos;

/// <param name="Top">Quantos veículos devolver, no máximo.</param>
public sealed record RecomendarVeiculosRequest(Guid CargaId, int Top = 5);
