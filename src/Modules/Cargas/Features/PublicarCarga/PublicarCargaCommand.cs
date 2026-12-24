using Mediator;

namespace FreteHub.Cargas.Features.PublicarCarga;

public sealed record PublicarCargaCommand(Guid EmbarcadorId, string ChaveDeIdempotencia, PublicarCargaRequest Dados)
    : ICommand<PublicarCargaResult>;
