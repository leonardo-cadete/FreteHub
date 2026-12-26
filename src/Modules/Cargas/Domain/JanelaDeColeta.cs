using FreteHub.Contracts.Comum.Erros;

namespace FreteHub.Cargas.Domain;

/// <summary>Período em que a carga pode ser coletada, sempre em UTC.</summary>
public sealed record JanelaDeColeta
{
    public JanelaDeColeta(DateTimeOffset inicio, DateTimeOffset fim)
    {
        Inicio = Ajustar(inicio);
        Fim = Ajustar(fim);

        if (Fim <= Inicio)
        {
            throw new RegraDeNegocioException("A janela de coleta deve terminar depois do início.");
        }
    }

    public DateTimeOffset Inicio { get; }
    public DateTimeOffset Fim { get; }

    // O banco guarda microssegundos. Sem o corte, uma janela menor que isso seria aceita e não poderia ser lida depois.
    private static DateTimeOffset Ajustar(DateTimeOffset instante) =>
        instante.ToUniversalTime().AddTicks(-(instante.Ticks % TimeSpan.TicksPerMicrosecond));
}
