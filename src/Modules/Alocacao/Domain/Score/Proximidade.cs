namespace FreteHub.Alocacao.Domain.Score;

/// <summary>Quanto menos o veículo roda vazio até a origem, melhor.</summary>
public sealed class Proximidade : ICriterioDeScore
{
    private const double LimiteEmKm = 500;

    public string Nome => nameof(Proximidade);

    public Avaliacao Avaliar(Carga carga, Candidato candidato)
    {
        var distancia = candidato.Posicao.DistanciaEmKmAte(carga.Origem);
        var nota = 100 * (1 - Math.Min(distancia, LimiteEmKm) / LimiteEmKm);

        return new Avaliacao((decimal)nota, $"Está a {distancia:0} km da origem.");
    }
}
