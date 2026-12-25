using FreteHub.Alocacao.Domain;
using FreteHub.Contracts.Eventos.Alocacao;
using Mediator;

namespace FreteHub.Alocacao.Features.CancelarAlocacao;

public sealed class CancelarAlocacaoHandler(IRepositorioDeAlocacoes alocacoes, TimeProvider relogio)
    : ICommandHandler<CancelarAlocacaoCommand, CancelarAlocacaoResponse>
{
    public async ValueTask<CancelarAlocacaoResponse> Handle(CancelarAlocacaoCommand comando, CancellationToken cancellationToken)
    {
        await using var transacao = await alocacoes.IniciarTransacaoAsync(cancellationToken);

        var alocacao = await alocacoes.BloquearCargaDaAlocacaoAsync(comando.Id, cancellationToken);
        var veiculo = await alocacoes.BloquearVeiculoAsync(alocacao.VeiculoId, cancellationToken);

        if (alocacao.Cancelar(veiculo, relogio.GetUtcNow()))
        {
            alocacoes.Publicar(new AlocacaoCancelada(alocacao.Id, alocacao.CargaId, alocacao.Numero));
            await transacao.ConfirmarAsync(cancellationToken);
        }

        return new CancelarAlocacaoResponse(alocacao.Id, alocacao.Status);
    }
}
