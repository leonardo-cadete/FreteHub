using FreteHub.Cargas.Infra;
using FreteHub.Contracts.Comum.Erros;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace FreteHub.Cargas.Features.ObterCarga;

public sealed class ObterCargaHandler(CargasDbContext contexto) : IQueryHandler<ObterCargaQuery, ObterCargaResponse>
{
    public async ValueTask<ObterCargaResponse> Handle(ObterCargaQuery consulta, CancellationToken cancellationToken) =>
        await contexto.Cargas
            .AsNoTracking()
            .Where(carga => carga.Id == consulta.Id)
            .Where(carga => consulta.RestritoAoDono == null || carga.EmbarcadorId == consulta.RestritoAoDono)
            .Select(carga => new ObterCargaResponse(
                carga.Id,
                carga.EmbarcadorId,
                carga.CriadaEm,
                new LocalResponse(carga.Origem.Cidade, carga.Origem.Coordenada.Latitude, carga.Origem.Coordenada.Longitude),
                new LocalResponse(carga.Destino.Cidade, carga.Destino.Coordenada.Latitude, carga.Destino.Coordenada.Longitude),
                carga.Peso.Kg,
                carga.Volume.M3,
                carga.Tipo,
                new JanelaDeColetaResponse(carga.Janela.Inicio, carga.Janela.Fim),
                carga.Status,
                carga.AlocacaoId))
            .SingleOrDefaultAsync(cancellationToken)
        ?? throw new RecursoNaoEncontradoException("Carga", consulta.Id);
}
