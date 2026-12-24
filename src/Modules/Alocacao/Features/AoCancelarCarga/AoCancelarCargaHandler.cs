using FreteHub.Alocacao.Infra;
using FreteHub.Contracts.Eventos.Cargas;
using Mediator;

namespace FreteHub.Alocacao.Features.AoCancelarCarga;

/// <summary>A carga cancelada deixa de ser elegível, mesmo que este evento chegue antes da publicação.</summary>
public sealed class AoCancelarCargaHandler(AlocacaoDbContext contexto) : INotificationHandler<CargaCancelada>
{
    public async ValueTask Handle(CargaCancelada evento, CancellationToken cancellationToken)
    {
        var carga = await contexto.ObterOuRegistrarCargaAsync(evento.Carga, cancellationToken);
        carga.Encerrar();

        await contexto.SaveChangesAsync(cancellationToken);
    }
}
