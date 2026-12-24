using Mediator;

namespace FreteHub.Cargas.Features.EntregarCarga;

public sealed record EntregarCargaCommand(Guid Id, Guid EmbarcadorId) : ICommand<EntregarCargaResponse>;
