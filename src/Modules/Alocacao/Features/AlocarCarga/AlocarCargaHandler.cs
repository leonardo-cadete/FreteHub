using FreteHub.Alocacao.Domain;
using FreteHub.Contracts.Comum.Erros;
using FreteHub.Contracts.Eventos.Alocacao;
using Mediator;

namespace FreteHub.Alocacao.Features.AlocarCarga;

public sealed class AlocarCargaHandler(IRepositorioDeAlocacoes alocacoes, TimeProvider relogio)
    : ICommandHandler<AlocarCargaCommand, AlocarCargaResult>
{
    public async ValueTask<AlocarCargaResult> Handle(AlocarCargaCommand comando, CancellationToken cancellationToken)
    {
        await using var transacao = await alocacoes.IniciarTransacaoAsync(cancellationToken);

        var carga = await alocacoes.BloquearCargaAsync(comando.CargaId, cancellationToken);

        // Antes dos filtros: repetir a chamada devolve a alocação existente mesmo que o veículo já esteja cheio.
        if (await alocacoes.ObterAtivaDaCargaAsync(carga.Id, cancellationToken) is { } existente)
        {
            return existente.VeiculoId == comando.VeiculoId
                ? new AlocarCargaResult(Responder(existente), Repetida: true)
                : throw new ConflitoException("A carga já está alocada a outro veículo.");
        }

        var veiculo = await alocacoes.BloquearVeiculoAsync(comando.VeiculoId, cancellationToken);
        var alocacao = Domain.Alocacao.Reservar(carga, veiculo, relogio.GetUtcNow());

        alocacoes.Adicionar(alocacao);
        alocacoes.Publicar(new AlocacaoConfirmada(alocacao.Id, carga.Id, alocacao.Numero));
        await transacao.ConfirmarAsync(cancellationToken);

        return new AlocarCargaResult(Responder(alocacao), Repetida: false);
    }

    private static AlocarCargaResponse Responder(Domain.Alocacao alocacao) =>
        new(alocacao.Id, alocacao.CargaId, alocacao.VeiculoId, alocacao.Status);
}
