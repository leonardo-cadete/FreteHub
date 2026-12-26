using Mediator;

namespace FreteHub.Alocacao.Features.AlocarAutomaticamente;

public sealed record AlocarAutomaticamenteCommand(Guid CargaId) : ICommand<AlocarAutomaticamenteResult>;
