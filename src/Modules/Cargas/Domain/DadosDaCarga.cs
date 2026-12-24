using FreteHub.Contracts.Eventos.Cargas;

namespace FreteHub.Cargas.Domain;

/// <summary>O que o embarcador informa ao publicar. Não muda depois.</summary>
public sealed record DadosDaCarga(
    Local Origem,
    Local Destino,
    Peso Peso,
    Volume Volume,
    TipoDeCarga Tipo,
    JanelaDeColeta Janela);
