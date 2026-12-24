namespace FreteHub.Contracts.Comum;

public static class Paginacao
{
    public const int TamanhoPadrao = 20;
    public const int TamanhoMaximo = 100;

    /// <summary>Maior página cujo deslocamento ainda cabe em um inteiro.</summary>
    public const int PaginaMaxima = int.MaxValue / TamanhoMaximo;
}
