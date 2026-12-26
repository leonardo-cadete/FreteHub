namespace FreteHub.Contracts.Comum;

/// <summary>
/// Identificador da operação em curso. Acompanha a execução pelas chamadas assíncronas, sem passar de método em método,
/// e vai junto com os eventos: assim, o que um contexto faz por causa de outro continua ligado ao pedido original.
/// </summary>
public static class Correlacao
{
    public const int TamanhoMaximo = 64;

    private static readonly AsyncLocal<string?> Valor = new();

    /// <summary>Nulo quando nenhuma requisição deu origem ao que está em execução, como no seed.</summary>
    public static string? Atual
    {
        get => Valor.Value;
        set => Valor.Value = value;
    }
}
