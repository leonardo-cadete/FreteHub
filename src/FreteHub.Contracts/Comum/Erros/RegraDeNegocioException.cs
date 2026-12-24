namespace FreteHub.Contracts.Comum.Erros;

/// <summary>O pedido é bem formado, mas o domínio não o permite no estado atual.</summary>
public sealed class RegraDeNegocioException(string mensagem) : Exception(mensagem);
