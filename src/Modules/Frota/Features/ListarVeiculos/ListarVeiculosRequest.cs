using FreteHub.Contracts.Comum;
using FreteHub.Contracts.Eventos.Frota;
using FreteHub.Frota.Domain;

namespace FreteHub.Frota.Features.ListarVeiculos;

public sealed record ListarVeiculosRequest(
    Guid? TransportadoraId,
    TipoDeVeiculo? Tipo,
    StatusDoVeiculo? Status,
    int Pagina = 1,
    int TamanhoPagina = Paginacao.TamanhoPadrao);
