using FreteHub.Contracts.Comum;
using Mediator;

namespace FreteHub.Cargas.Features.ListarCargas;

/// <param name="RestritoAoDono">Embarcador a que a busca se limita; nulo para quem enxerga tudo.</param>
public sealed record ListarCargasQuery(ListarCargasRequest Filtro, Guid? RestritoAoDono)
    : IQuery<ResultadoPaginado<CargaListada>>;
