using FreteHub.Alocacao.Infra;
using FreteHub.Contracts.Comum.Erros;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace FreteHub.Alocacao.Features.ObterAlocacao;

public sealed class ObterAlocacaoHandler(AlocacaoDbContext contexto) : IQueryHandler<ObterAlocacaoQuery, ObterAlocacaoResponse>
{
    public async ValueTask<ObterAlocacaoResponse> Handle(ObterAlocacaoQuery consulta, CancellationToken cancellationToken) =>
        await contexto.Alocacoes
            .AsNoTracking()
            .Where(alocacao => alocacao.Id == consulta.Id)
            .Select(alocacao => new ObterAlocacaoResponse(
                alocacao.Id,
                alocacao.CargaId,
                alocacao.VeiculoId,
                alocacao.Reservado.PesoKg,
                alocacao.Reservado.VolumeM3,
                alocacao.Status,
                alocacao.CriadaEm,
                alocacao.FinalizadaEm))
            .SingleOrDefaultAsync(cancellationToken)
        ?? throw new RecursoNaoEncontradoException("Alocação", consulta.Id);
}
