using FreteHub.Contracts.Comum.Erros;
using FreteHub.Contracts.Comum.Outbox;
using FreteHub.Contracts.Eventos.Frota;
using FreteHub.Frota.Domain;
using FreteHub.Frota.Infra;
using Mediator;

namespace FreteHub.Frota.Features.AlterarVeiculo;

public sealed class AlterarVeiculoHandler(FrotaDbContext frota, TimeProvider relogio) : ICommandHandler<AlterarVeiculoCommand>
{
    public async ValueTask<Unit> Handle(AlterarVeiculoCommand comando, CancellationToken cancellationToken)
    {
        var veiculo = await frota.ObterVeiculoDaTransportadoraAsync(comando.Id, comando.TransportadoraId, cancellationToken);

        if (veiculo.Status == StatusDoVeiculo.Inativo)
        {
            throw new RegraDeNegocioException("Um veículo inativo não pode ser alterado.");
        }

        var dados = comando.Dados;
        veiculo.Placa = FormatoDePlaca.Normalizar(dados.Placa);
        veiculo.Tipo = dados.Tipo;
        veiculo.CapacidadePesoKg = dados.CapacidadePesoKg;
        veiculo.CapacidadeVolumeM3 = dados.CapacidadeVolumeM3;
        veiculo.Latitude = dados.Latitude!.Value;
        veiculo.Longitude = dados.Longitude!.Value;
        veiculo.Versao++;

        frota.Outbox.Add(MensagemOutbox.De(new VeiculoAlterado(veiculo.Retratar()), relogio.GetUtcNow()));
        await frota.SalvarAsync(cancellationToken);

        return Unit.Value;
    }
}
