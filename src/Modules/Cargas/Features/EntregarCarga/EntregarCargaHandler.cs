using FreteHub.Cargas.Domain;
using FreteHub.Contracts.Eventos.Cargas;
using Mediator;

namespace FreteHub.Cargas.Features.EntregarCarga;

public sealed class EntregarCargaHandler(IRepositorioDeCargas cargas) : ICommandHandler<EntregarCargaCommand, EntregarCargaResponse>
{
    public async ValueTask<EntregarCargaResponse> Handle(EntregarCargaCommand comando, CancellationToken cancellationToken)
    {
        var carga = await cargas.AlterarAsync(
            comando.Id,
            comando.EmbarcadorId,
            carga => carga.Entregar() ? new CargaEntregue(carga.Retratar()) : null,
            cancellationToken);

        return new EntregarCargaResponse(carga.Id, carga.Status);
    }
}
