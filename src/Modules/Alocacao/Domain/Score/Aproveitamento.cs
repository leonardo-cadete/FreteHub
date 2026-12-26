namespace FreteHub.Alocacao.Domain.Score;

/// <summary>Quanto mais cheio o veículo fica, melhor.</summary>
public sealed class Aproveitamento : ICriterioDeScore
{
    public string Nome => nameof(Aproveitamento);

    public Avaliacao Avaliar(Carga carga, Candidato candidato)
    {
        var ocupacao = Ocupacao.DepoisDeReceber(carga, candidato);

        return new Avaliacao(100 * ocupacao.Maior, $"Com a carga, fica {100 * ocupacao.Maior:0}% ocupado.");
    }
}
