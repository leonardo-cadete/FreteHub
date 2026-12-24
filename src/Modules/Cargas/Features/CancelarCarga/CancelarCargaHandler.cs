using FreteHub.Cargas.Domain;
using FreteHub.Contracts.Eventos.Cargas;
using Mediator;

namespace FreteHub.Cargas.Features.CancelarCarga;

public sealed class CancelarCargaHandler(IRepositorioDeCargas cargas) : ICommandHandler<CancelarCargaCommand, CancelarCargaResponse>
{
    public async ValueTask<CancelarCargaResponse> Handle(CancelarCargaCommand comando, CancellationToken cancellationToken)
    {
        var carga = await cargas.ObterAsync(comando.Id, comando.EmbarcadorId, cancellationToken);

        if (carga.Cancelar())
        {
            await cargas.SalvarAsync(new CargaCancelada(carga.Retratar()), cancellationToken);
        }

        return new CancelarCargaResponse(carga.Id, carga.Status);
    }
}
