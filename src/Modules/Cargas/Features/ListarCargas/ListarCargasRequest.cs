using FreteHub.Cargas.Domain;
using FreteHub.Contracts.Comum;

namespace FreteHub.Cargas.Features.ListarCargas;

/// <param name="De">Criadas a partir deste instante, inclusive.</param>
/// <param name="Ate">Criadas até este instante, inclusive.</param>
public sealed record ListarCargasRequest(
    Guid? EmbarcadorId,
    StatusDaCarga? Status,
    DateTimeOffset? De,
    DateTimeOffset? Ate,
    int Pagina = 1,
    int TamanhoPagina = Paginacao.TamanhoPadrao);
