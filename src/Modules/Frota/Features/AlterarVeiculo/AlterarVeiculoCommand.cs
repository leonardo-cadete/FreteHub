using Mediator;

namespace FreteHub.Frota.Features.AlterarVeiculo;

public sealed record AlterarVeiculoCommand(Guid Id, Guid TransportadoraId, AlterarVeiculoRequest Dados) : ICommand;
