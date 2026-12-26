namespace FreteHub.Alocacao.Domain.Score;

/// <summary>Encher o peso e deixar o volume vazio, ou o contrário, desperdiça veículo.</summary>
public sealed class Equilibrio : ICriterioDeScore
{
    public string Nome => nameof(Equilibrio);

    public Avaliacao Avaliar(Carga carga, Candidato candidato)
    {
        var ocupacao = Ocupacao.DepoisDeReceber(carga, candidato);

        return new Avaliacao(
            100 * (1 - Math.Abs(ocupacao.Peso - ocupacao.Volume)),
            $"Usa {100 * ocupacao.Peso:0}% do peso e {100 * ocupacao.Volume:0}% do volume.");
    }
}
