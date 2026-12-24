using Mediator;

namespace FreteHub.Cargas.Features.CancelarCarga;

public sealed record CancelarCargaCommand(Guid Id, Guid EmbarcadorId) : ICommand<CancelarCargaResponse>;
