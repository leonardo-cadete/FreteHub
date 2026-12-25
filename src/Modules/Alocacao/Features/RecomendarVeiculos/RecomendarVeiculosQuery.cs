using Mediator;

namespace FreteHub.Alocacao.Features.RecomendarVeiculos;

public sealed record RecomendarVeiculosQuery(Guid CargaId, int Top) : IQuery<RecomendarVeiculosResponse>;
