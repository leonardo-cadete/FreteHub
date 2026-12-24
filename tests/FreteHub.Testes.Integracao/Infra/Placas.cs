namespace FreteHub.Testes.Integracao.Infra;

/// <summary>Placas que não se repetem, para que os testes dividam o mesmo banco sem interferir entre si.</summary>
public static class Placas
{
    private static int _ultima;

    public static string Nova() => $"TST-{Interlocked.Increment(ref _ultima):0000}";
}
