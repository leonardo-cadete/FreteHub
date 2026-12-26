namespace FreteHub.Alocacao.Domain.Score;

/// <summary>Quanto do veículo fica tomado, em cada medida: 0 é vazio e 1 é cheio.</summary>
public sealed record Ocupacao(decimal Peso, decimal Volume)
{
    public decimal Maior => Math.Max(Peso, Volume);

    public static Ocupacao DepoisDeReceber(Carga carga, Candidato candidato)
    {
        var total = candidato.Reservado + carga.Medida;

        return new Ocupacao(total.PesoKg / candidato.Capacidade.PesoKg, total.VolumeM3 / candidato.Capacidade.VolumeM3);
    }
}
