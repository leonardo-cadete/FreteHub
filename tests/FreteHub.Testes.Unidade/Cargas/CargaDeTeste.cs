using FreteHub.Cargas.Domain;
using FreteHub.Contracts.Eventos.Cargas;

namespace FreteHub.Testes.Unidade.Cargas;

/// <summary>Cargas válidas, prontas em cada etapa do ciclo de vida.</summary>
public static class CargaDeTeste
{
    public static readonly DateTimeOffset Agora = new(2027, 1, 10, 12, 0, 0, TimeSpan.Zero);

    public static readonly DadosDaCarga Dados = new(
        new Local("Sorriso", new Coordenada(-12.54, -55.72)),
        new Local("Santos", new Coordenada(-23.96, -46.33)),
        new Peso(12_000),
        new Volume(40),
        TipoDeCarga.Granel,
        new JanelaDeColeta(Agora.AddDays(1), Agora.AddDays(2)));

    public static Carga Publicar(DadosDaCarga? dados = null, Guid? embarcadorId = null) =>
        Carga.Publicar(Guid.NewGuid(), embarcadorId ?? Guid.NewGuid(), new PedidoDePublicacao("chave", "resumo"), dados ?? Dados, Agora);

    public static Carga Em(StatusDaCarga status, Guid? embarcadorId = null)
    {
        var carga = Publicar(embarcadorId: embarcadorId);

        if (status is StatusDaCarga.Alocada or StatusDaCarga.Entregue)
        {
            carga.ConfirmarAlocacao(Guid.NewGuid(), numero: 1);
        }

        if (status == StatusDaCarga.Entregue)
        {
            carga.Entregar();
        }

        if (status == StatusDaCarga.Cancelada)
        {
            carga.Cancelar();
        }

        return carga;
    }
}
