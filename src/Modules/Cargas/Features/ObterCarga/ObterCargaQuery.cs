using Mediator;

namespace FreteHub.Cargas.Features.ObterCarga;

/// <param name="RestritoAoDono">Embarcador a que a busca se limita; nulo para quem enxerga tudo.</param>
public sealed record ObterCargaQuery(Guid Id, Guid? RestritoAoDono) : IQuery<ObterCargaResponse>;
