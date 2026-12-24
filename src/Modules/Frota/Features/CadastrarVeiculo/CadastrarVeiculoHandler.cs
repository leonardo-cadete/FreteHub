using FreteHub.Contracts.Comum.Outbox;
using FreteHub.Contracts.Eventos.Frota;
using FreteHub.Frota.Domain;
using FreteHub.Frota.Infra;
using Mediator;

namespace FreteHub.Frota.Features.CadastrarVeiculo;

public sealed class CadastrarVeiculoHandler(FrotaDbContext frota, TimeProvider relogio)
    : ICommandHandler<CadastrarVeiculoCommand, CadastrarVeiculoResponse>
{
    public async ValueTask<CadastrarVeiculoResponse> Handle(CadastrarVeiculoCommand comando, CancellationToken cancellationToken)
    {
        var dados = comando.Dados;
        var veiculo = new Veiculo
        {
            Id = Guid.CreateVersion7(),
            TransportadoraId = comando.TransportadoraId,
            Placa = FormatoDePlaca.Normalizar(dados.Placa),
            Tipo = dados.Tipo,
            CapacidadePesoKg = dados.CapacidadePesoKg,
            CapacidadeVolumeM3 = dados.CapacidadeVolumeM3,
            Latitude = dados.Latitude!.Value,
            Longitude = dados.Longitude!.Value,
            Status = StatusDoVeiculo.Ativo,
            Versao = 1
        };

        frota.Veiculos.Add(veiculo);
        frota.Outbox.Add(MensagemOutbox.De(new VeiculoCadastrado(veiculo.Retratar()), relogio.GetUtcNow()));
        await frota.SalvarAsync(cancellationToken);

        return new CadastrarVeiculoResponse(veiculo.Id);
    }
}
