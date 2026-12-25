using FreteHub.Cargas.Infra;
using FreteHub.Contracts.Eventos.Alocacao;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace FreteHub.Cargas.Features.AoCancelarAlocacao;

/// <summary>A carga volta de Alocada para Publicada. Quem decide se o aviso ainda vale é a própria carga.</summary>
public sealed class AoCancelarAlocacaoHandler(CargasDbContext contexto) : INotificationHandler<AlocacaoCancelada>
{
    public async ValueTask Handle(AlocacaoCancelada evento, CancellationToken cancellationToken)
    {
        var carga = await contexto.Cargas.SingleAsync(c => c.Id == evento.CargaId, cancellationToken);
        carga.CancelarAlocacao(evento.Numero);

        await contexto.SaveChangesAsync(cancellationToken);
    }
}
