using Mediator;

namespace FreteHub.Alocacao.Features.AlocarCarga;

public sealed record AlocarCargaCommand(Guid CargaId, Guid VeiculoId) : ICommand<AlocarCargaResult>;
