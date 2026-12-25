using FreteHub.Alocacao.Domain;
using FreteHub.Contracts.Eventos.Cargas;
using Mediator;

namespace FreteHub.Alocacao.Features.AoCancelarCarga;

/// <summary>
/// Cancela a alocação ativa e libera a capacidade. Não avisa Cargas: foi de lá que o cancelamento veio.
/// A carga deixa de ser elegível mesmo que este evento chegue antes da publicação.
/// </summary>
public sealed class AoCancelarCargaHandler(IRepositorioDeAlocacoes alocacoes, TimeProvider relogio) : INotificationHandler<CargaCancelada>
{
    public async ValueTask Handle(CargaCancelada evento, CancellationToken cancellationToken)
    {
        await using var transacao = await alocacoes.IniciarTransacaoAsync(cancellationToken);

        var carga = await alocacoes.BloquearOuRegistrarCargaAsync(evento.Carga, cancellationToken);
        carga.Encerrar();

        if (await alocacoes.ObterAtivaDaCargaAsync(carga.Id, cancellationToken) is { } alocacao)
        {
            var veiculo = await alocacoes.BloquearVeiculoAsync(alocacao.VeiculoId, cancellationToken);
            alocacao.Cancelar(veiculo, relogio.GetUtcNow());
        }

        await transacao.ConfirmarAsync(cancellationToken);
    }
}
