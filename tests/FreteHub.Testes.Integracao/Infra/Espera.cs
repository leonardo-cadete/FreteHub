namespace FreteHub.Testes.Integracao.Infra;

/// <summary>Espera pela consistência eventual: repete a leitura até a condição valer, com limite de tempo.</summary>
public static class Espera
{
    private static readonly TimeSpan Limite = TimeSpan.FromSeconds(15);

    public static async Task<T> AteAsync<T>(Func<Task<T>> ler, Func<T, bool> condicao)
    {
        var prazo = DateTimeOffset.UtcNow + Limite;

        while (true)
        {
            var lido = await ler();
            if (condicao(lido))
            {
                return lido;
            }

            Assert.True(DateTimeOffset.UtcNow < prazo, $"A condição não foi atendida em {Limite}. Última leitura: {lido}");
            await Task.Delay(50, TestContext.Current.CancellationToken);
        }
    }
}
