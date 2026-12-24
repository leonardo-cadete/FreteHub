using FreteHub.Alocacao.Infra;
using FreteHub.Contracts.Eventos.Cargas;
using Mediator;

namespace FreteHub.Alocacao.Features.AoEntregarCarga;

/// <summary>A carga entregue deixa de ser elegível, mesmo que este evento chegue antes da publicação.</summary>
public sealed class AoEntregarCargaHandler(AlocacaoDbContext contexto) : INotificationHandler<CargaEntregue>
{
    public async ValueTask Handle(CargaEntregue evento, CancellationToken cancellationToken)
    {
        var carga = await contexto.ObterOuRegistrarCargaAsync(evento.Carga, cancellationToken);
        carga.Encerrar();

        await contexto.SaveChangesAsync(cancellationToken);
    }
}
