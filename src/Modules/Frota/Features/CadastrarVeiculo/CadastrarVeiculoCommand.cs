using Mediator;

namespace FreteHub.Frota.Features.CadastrarVeiculo;

public sealed record CadastrarVeiculoCommand(Guid TransportadoraId, CadastrarVeiculoRequest Dados)
    : ICommand<CadastrarVeiculoResponse>;
