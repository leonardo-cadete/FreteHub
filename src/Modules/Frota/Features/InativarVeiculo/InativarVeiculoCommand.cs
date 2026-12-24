using Mediator;

namespace FreteHub.Frota.Features.InativarVeiculo;

public sealed record InativarVeiculoCommand(Guid Id, Guid TransportadoraId) : ICommand;
