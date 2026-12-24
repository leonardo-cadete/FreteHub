using FreteHub.Contracts.Comum.Erros;

namespace FreteHub.Cargas.Domain;

/// <summary>Período em que a carga pode ser coletada, sempre em UTC.</summary>
public sealed record JanelaDeColeta
{
    public JanelaDeColeta(DateTimeOffset inicio, DateTimeOffset fim)
    {
        if (fim <= inicio)
        {
            throw new RegraDeNegocioException("A janela de coleta deve terminar depois do início.");
        }

        Inicio = inicio.ToUniversalTime();
        Fim = fim.ToUniversalTime();
    }

    public DateTimeOffset Inicio { get; }
    public DateTimeOffset Fim { get; }
}
