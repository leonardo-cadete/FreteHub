namespace FreteHub.Alocacao;

public sealed class OpcoesDeRecomendacao
{
    public const string Secao = "Recomendacao";

    /// <summary>Peso de cada critério, pelo nome. Só a proporção importa: 40, 35 e 25 valem o mesmo que 8, 7 e 5.</summary>
    public Dictionary<string, decimal> Pesos { get; } = new(StringComparer.OrdinalIgnoreCase);
}
