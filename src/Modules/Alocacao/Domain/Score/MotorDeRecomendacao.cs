namespace FreteHub.Alocacao.Domain.Score;

/// <summary>Dá nota aos candidatos e escolhe os melhores. Não conhece nenhum critério em particular.</summary>
public sealed class MotorDeRecomendacao(IEnumerable<ICriterioDeScore> criterios, IReadOnlyDictionary<string, decimal> pesos)
{
    // A maior nota primeiro. No empate, o menor id.
    private static readonly Comparer<Recomendacao> MelhorPrimeiro = Comparer<Recomendacao>.Create((a, b) =>
        a.Nota != b.Nota ? b.Nota.CompareTo(a.Nota) : a.VeiculoId.CompareTo(b.VeiculoId));

    private readonly (ICriterioDeScore Criterio, decimal Peso)[] _criterios =
        [.. criterios.Select(criterio => (criterio, pesos[criterio.Nome]))];

    /// <summary>Lê um candidato por vez e guarda só os melhores: a memória não cresce com a frota.</summary>
    public async Task<IReadOnlyList<Recomendacao>> EscolherAsync(
        Carga carga,
        IAsyncEnumerable<Candidato> candidatos,
        int quantos,
        CancellationToken cancellationToken)
    {
        var melhores = new SortedSet<Recomendacao>(MelhorPrimeiro);

        await foreach (var candidato in candidatos.WithCancellation(cancellationToken))
        {
            melhores.Add(Avaliar(carga, candidato));

            if (melhores.Count > quantos)
            {
                melhores.Remove(melhores.Max!);
            }
        }

        return [.. melhores];
    }

    private Recomendacao Avaliar(Carga carga, Candidato candidato)
    {
        var avaliacoes = Array.ConvertAll(_criterios, item => (item.Criterio, item.Peso, Avaliacao: item.Criterio.Avaliar(carga, candidato)));

        // Arredonda antes da média, para que ela possa ser refeita a partir das notas exibidas.
        var notas = Array.ConvertAll(avaliacoes, item => new NotaDoCriterio(item.Criterio.Nome, item.Peso, Arredondar(item.Avaliacao.Nota)));
        var media = notas.Sum(nota => nota.Peso * nota.Nota) / notas.Sum(nota => nota.Peso);

        return new Recomendacao(
            candidato.VeiculoId,
            Arredondar(media),
            notas,
            string.Join(' ', avaliacoes.Select(item => item.Avaliacao.Explicacao)));
    }

    private static decimal Arredondar(decimal nota) => Math.Round(nota, 2, MidpointRounding.AwayFromZero);
}
