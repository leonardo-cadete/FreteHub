namespace FreteHub.Contracts.Comum;

public sealed record ResultadoPaginado<T>(IReadOnlyList<T> Itens, int Pagina, int TamanhoPagina, int TotalDeItens);
