namespace FreteHub.Contracts.Comum.Erros;

/// <summary>O pedido perdeu uma disputa ou contradiz algo já registrado.</summary>
public sealed class ConflitoException(string mensagem) : Exception(mensagem);
