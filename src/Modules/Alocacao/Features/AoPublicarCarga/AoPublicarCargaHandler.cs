using FreteHub.Alocacao.Infra;
using FreteHub.Contracts.Eventos.Cargas;
using Mediator;

namespace FreteHub.Alocacao.Features.AoPublicarCarga;

/// <summary>Registra a carga como elegível. A que já é conhecida fica como está, inclusive se já foi encerrada.</summary>
public sealed class AoPublicarCargaHandler(AlocacaoDbContext contexto) : INotificationHandler<CargaPublicada>
{
    public async ValueTask Handle(CargaPublicada evento, CancellationToken cancellationToken)
    {
        await contexto.ObterOuRegistrarCargaAsync(evento.Carga, cancellationToken);
        await contexto.SaveChangesAsync(cancellationToken);
    }
}
