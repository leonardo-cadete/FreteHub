using FreteHub.Alocacao.Domain;
using FreteHub.Alocacao.Domain.Score;
using Mediator;

namespace FreteHub.Alocacao.Features.RecomendarVeiculos;

public sealed class RecomendarVeiculosHandler(ILeituraParaRecomendacao leitura, MotorDeRecomendacao motor)
    : IQueryHandler<RecomendarVeiculosQuery, RecomendarVeiculosResponse>
{
    public async ValueTask<RecomendarVeiculosResponse> Handle(RecomendarVeiculosQuery consulta, CancellationToken cancellationToken)
    {
        // Sem um instante único, uma alocação feita entre duas contagens impediria a soma de fechar.
        await using var instante = await leitura.FixarInstanteAsync(cancellationToken);

        var carga = await leitura.ObterCargaAsync(consulta.CargaId, cancellationToken);
        carga.ExigirAberta();

        var aplicados = new List<FiltroEliminatorio>();
        var analisados = await leitura.ContarVeiculosAsync(aplicados, cancellationToken);
        var restantes = analisados;
        var eliminados = new List<VeiculosEliminados>();

        foreach (var filtro in FiltroEliminatorio.Para(carga))
        {
            aplicados.Add(filtro);

            var aprovados = await leitura.ContarVeiculosAsync(aplicados, cancellationToken);
            eliminados.Add(new VeiculosEliminados(filtro.Motivo, restantes - aprovados));
            restantes = aprovados;
        }

        var recomendacoes = await motor.EscolherAsync(carga, leitura.LerCandidatos(aplicados), consulta.Top, cancellationToken);

        return new RecomendarVeiculosResponse(carga.Id, analisados, eliminados, restantes, recomendacoes);
    }
}
