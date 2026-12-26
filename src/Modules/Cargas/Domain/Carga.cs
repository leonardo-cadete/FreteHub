using FreteHub.Contracts.Comum.Erros;
using FreteHub.Contracts.Eventos.Cargas;

namespace FreteHub.Cargas.Domain;

/// <summary>
/// Carga publicada por um embarcador. É a única responsável pelo próprio ciclo de vida:
/// Publicada ⇄ Alocada → Entregue, e Cancelada a partir de Publicada ou Alocada.
/// </summary>
public sealed class Carga
{
    private Carga()
    {
    }

    public Guid Id { get; private init; }
    public Guid EmbarcadorId { get; private init; }
    public DateTimeOffset CriadaEm { get; private init; }
    public string ChaveDeIdempotencia { get; private init; } = "";
    public string ResumoDoPedido { get; private init; } = "";
    public Local Origem { get; private init; } = null!;
    public Local Destino { get; private init; } = null!;
    public Peso Peso { get; private init; } = null!;
    public Volume Volume { get; private init; } = null!;
    public TipoDeCarga Tipo { get; private init; }
    public JanelaDeColeta Janela { get; private init; } = null!;
    public StatusDaCarga Status { get; private set; }

    /// <summary>
    /// Alocação que vale para a carga, até onde ela sabe: se Entregue, a última de que teve notícia antes da entrega.
    /// </summary>
    public Guid? AlocacaoId { get; private set; }

    /// <summary>
    /// Número da alocação mais recente de que a carga teve notícia. Cada realocação da mesma carga recebe um número maior,
    /// e é isso que permite reconhecer um aviso atrasado.
    /// </summary>
    public int UltimaAlocacao { get; private set; }

    private bool Encerrada => Status is StatusDaCarga.Entregue or StatusDaCarga.Cancelada;

    public static Carga Publicar(Guid id, Guid embarcadorId, PedidoDePublicacao pedido, DadosDaCarga dados, DateTimeOffset agora)
    {
        if (dados.Origem.Coordenada == dados.Destino.Coordenada)
        {
            throw new RegraDeNegocioException("A origem deve ser diferente do destino.");
        }

        if (dados.Janela.Inicio <= agora)
        {
            throw new RegraDeNegocioException("A janela de coleta deve começar no futuro.");
        }

        return new Carga
        {
            Id = id,
            EmbarcadorId = embarcadorId,
            CriadaEm = agora,
            ChaveDeIdempotencia = pedido.Chave,
            ResumoDoPedido = pedido.ResumoDoConteudo,
            Origem = dados.Origem,
            Destino = dados.Destino,
            Peso = dados.Peso,
            Volume = dados.Volume,
            Tipo = dados.Tipo,
            Janela = dados.Janela,
            Status = StatusDaCarga.Publicada
        };
    }

    public bool NasceuDe(PedidoDePublicacao pedido) =>
        pedido == new PedidoDePublicacao(ChaveDeIdempotencia, ResumoDoPedido);

    /// <returns>Falso quando a carga já estava cancelada e nada mudou.</returns>
    public bool Cancelar()
    {
        if (Status == StatusDaCarga.Cancelada)
        {
            return false;
        }

        if (Status == StatusDaCarga.Entregue)
        {
            throw new RegraDeNegocioException("Uma carga entregue não pode ser cancelada.");
        }

        Status = StatusDaCarga.Cancelada;
        AlocacaoId = null;
        return true;
    }

    /// <returns>Falso quando a carga já estava entregue e nada mudou.</returns>
    public bool Entregar()
    {
        if (Status == StatusDaCarga.Entregue)
        {
            return false;
        }

        if (Status != StatusDaCarga.Alocada)
        {
            throw new RegraDeNegocioException($"Só uma carga alocada pode ser entregue. Esta está {Status}.");
        }

        Status = StatusDaCarga.Entregue;
        return true;
    }

    /// <summary>
    /// Registra que a Alocação reservou um veículo. Avisos chegam repetidos e fora de ordem,
    /// então só vale o de número maior que o último conhecido.
    /// </summary>
    public void ConfirmarAlocacao(Guid alocacaoId, int numero)
    {
        if (Encerrada || numero <= UltimaAlocacao)
        {
            return;
        }

        Status = StatusDaCarga.Alocada;
        AlocacaoId = alocacaoId;
        UltimaAlocacao = numero;
    }

    /// <summary>
    /// Registra que a alocação foi desfeita. O cancelamento de uma alocação anterior é ignorado.
    /// O que chega antes da própria confirmação fica anotado, e a confirmação atrasada perde o efeito.
    /// </summary>
    public void CancelarAlocacao(int numero)
    {
        if (Encerrada || numero < UltimaAlocacao)
        {
            return;
        }

        Status = StatusDaCarga.Publicada;
        AlocacaoId = null;
        UltimaAlocacao = numero;
    }

    public RetratoDaCarga Retratar() => new(
        Id,
        Tipo,
        Peso.Kg,
        Volume.M3,
        Origem.Coordenada.Latitude,
        Origem.Coordenada.Longitude);
}
