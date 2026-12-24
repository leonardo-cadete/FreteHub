using FreteHub.Contracts.Comum;
using Mediator;

namespace FreteHub.Frota.Features.ListarVeiculos;

/// <param name="RestritoAoDono">Transportadora a que a busca se limita; nulo para quem enxerga tudo.</param>
public sealed record ListarVeiculosQuery(ListarVeiculosRequest Filtro, Guid? RestritoAoDono)
    : IQuery<ResultadoPaginado<VeiculoListado>>;
