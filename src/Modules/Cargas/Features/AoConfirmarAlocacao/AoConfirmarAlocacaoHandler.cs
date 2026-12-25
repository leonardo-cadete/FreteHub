using FreteHub.Cargas.Infra;
using FreteHub.Contracts.Eventos.Alocacao;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace FreteHub.Cargas.Features.AoConfirmarAlocacao;

/// <summary>A carga passa de Publicada para Alocada. Quem decide se o aviso ainda vale é a própria carga.</summary>
public sealed class AoConfirmarAlocacaoHandler(CargasDbContext contexto) : INotificationHandler<AlocacaoConfirmada>
{
    public async ValueTask Handle(AlocacaoConfirmada evento, CancellationToken cancellationToken)
    {
        var carga = await contexto.Cargas.SingleAsync(c => c.Id == evento.CargaId, cancellationToken);
        carga.ConfirmarAlocacao(evento.AlocacaoId, evento.Numero);

        await contexto.SaveChangesAsync(cancellationToken);
    }
}
