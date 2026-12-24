using Mediator;

namespace FreteHub.Frota.Features.ObterVeiculo;

/// <param name="RestritoAoDono">Transportadora a que a busca se limita; nulo para quem enxerga tudo.</param>
public sealed record ObterVeiculoQuery(Guid Id, Guid? RestritoAoDono) : IQuery<ObterVeiculoResponse>;
