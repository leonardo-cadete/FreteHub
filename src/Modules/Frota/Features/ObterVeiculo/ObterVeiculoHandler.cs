using FreteHub.Contracts.Comum.Erros;
using FreteHub.Frota.Infra;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace FreteHub.Frota.Features.ObterVeiculo;

public sealed class ObterVeiculoHandler(FrotaDbContext frota) : IQueryHandler<ObterVeiculoQuery, ObterVeiculoResponse>
{
    public async ValueTask<ObterVeiculoResponse> Handle(ObterVeiculoQuery consulta, CancellationToken cancellationToken) =>
        await frota.Veiculos
            .AsNoTracking()
            .Where(veiculo => veiculo.Id == consulta.Id)
            .Where(veiculo => consulta.RestritoAoDono == null || veiculo.TransportadoraId == consulta.RestritoAoDono)
            .Select(veiculo => new ObterVeiculoResponse(
                veiculo.Id,
                veiculo.TransportadoraId,
                veiculo.Placa,
                veiculo.Tipo,
                veiculo.CapacidadePesoKg,
                veiculo.CapacidadeVolumeM3,
                veiculo.Latitude,
                veiculo.Longitude,
                veiculo.Status))
            .SingleOrDefaultAsync(cancellationToken)
        ?? throw new RecursoNaoEncontradoException("Veículo", consulta.Id);
}
