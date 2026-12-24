using FreteHub.Cargas.Domain;
using FreteHub.Contracts.Eventos.Cargas;
using Mediator;

namespace FreteHub.Cargas.Features.EntregarCarga;

public sealed class EntregarCargaHandler(IRepositorioDeCargas cargas) : ICommandHandler<EntregarCargaCommand, EntregarCargaResponse>
{
    public async ValueTask<EntregarCargaResponse> Handle(EntregarCargaCommand comando, CancellationToken cancellationToken)
    {
        var carga = await cargas.ObterAsync(comando.Id, comando.EmbarcadorId, cancellationToken);

        if (carga.Entregar())
        {
            await cargas.SalvarAsync(new CargaEntregue(carga.Retratar()), cancellationToken);
        }

        return new EntregarCargaResponse(carga.Id, carga.Status);
    }
}
