using FreteHub.Alocacao.Domain;

namespace FreteHub.Alocacao.Features.RecomendarVeiculos;

public sealed record VeiculosEliminados(MotivoDeEliminacao Filtro, int Quantidade);
