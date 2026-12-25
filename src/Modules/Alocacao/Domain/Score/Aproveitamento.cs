namespace FreteHub.Alocacao.Domain.Score;

/// <summary>Quanto mais cheio o veículo fica, melhor.</summary>
public sealed class Aproveitamento : ICriterioDeScore
{
    public string Nome => nameof(Aproveitamento);

    public Avaliacao Avaliar(Carga carga, Veiculo veiculo)
    {
        var ocupacao = Ocupacao.DepoisDeReceber(carga, veiculo);

        return new Avaliacao(100 * ocupacao.Maior, $"Com a carga, fica {100 * ocupacao.Maior:0}% ocupado.");
    }
}
