namespace FreteHub.Cargas.Domain;

/// <summary>
/// Identifica o pedido que criou a carga. A chave reconhece a repetição;
/// o resumo do conteúdo revela a chave reaproveitada para outra carga.
/// </summary>
public sealed record PedidoDePublicacao(string Chave, string ResumoDoConteudo);
