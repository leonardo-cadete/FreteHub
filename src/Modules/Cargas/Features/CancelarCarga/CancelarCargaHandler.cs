using FreteHub.Cargas.Domain;
using FreteHub.Contracts.Eventos.Cargas;
using Mediator;

namespace FreteHub.Cargas.Features.CancelarCarga;

public sealed class CancelarCargaHandler(IRepositorioDeCargas cargas) : ICommandHandler<CancelarCargaCommand, CancelarCargaResponse>
{
    public async ValueTask<CancelarCargaResponse> Handle(CancelarCargaCommand comando, CancellationToken cancellationToken)
    {
        var carga = await cargas.AlterarAsync(
            comando.Id,
            comando.EmbarcadorId,
            carga => carga.Cancelar() ? new CargaCancelada(carga.Retratar()) : null,
            cancellationToken);

        return new CancelarCargaResponse(carga.Id, carga.Status);
    }
}
