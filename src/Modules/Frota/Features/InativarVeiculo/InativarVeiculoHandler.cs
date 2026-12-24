using FreteHub.Contracts.Comum.Outbox;
using FreteHub.Contracts.Eventos.Frota;
using FreteHub.Frota.Domain;
using FreteHub.Frota.Infra;
using Mediator;

namespace FreteHub.Frota.Features.InativarVeiculo;

public sealed class InativarVeiculoHandler(FrotaDbContext frota, TimeProvider relogio) : ICommandHandler<InativarVeiculoCommand>
{
    public async ValueTask<Unit> Handle(InativarVeiculoCommand comando, CancellationToken cancellationToken)
    {
        var veiculo = await frota.ObterVeiculoDaTransportadoraAsync(comando.Id, comando.TransportadoraId, cancellationToken);

        if (veiculo.Status == StatusDoVeiculo.Inativo)
        {
            return Unit.Value;
        }

        veiculo.Status = StatusDoVeiculo.Inativo;
        veiculo.Versao++;

        frota.Outbox.Add(MensagemOutbox.De(new VeiculoInativado(veiculo.Retratar()), relogio.GetUtcNow()));
        await frota.SalvarAsync(cancellationToken);

        return Unit.Value;
    }
}
