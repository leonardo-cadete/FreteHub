using FreteHub.Alocacao.Domain.Score;

namespace FreteHub.Alocacao.Features.RecomendarVeiculos;

/// <param name="Eliminados">Cada veículo conta uma vez só, no primeiro filtro que o barrou.</param>
/// <param name="Candidatos">Quantos passaram por todos os filtros e receberam nota.</param>
public sealed record RecomendarVeiculosResponse(
    Guid CargaId,
    int VeiculosAnalisados,
    IReadOnlyList<VeiculosEliminados> Eliminados,
    int Candidatos,
    IReadOnlyList<Recomendacao> Recomendacoes);
