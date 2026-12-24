using FluentValidation;
using FreteHub.Contracts.Comum;

namespace FreteHub.Frota.Features.ListarVeiculos;

public sealed class ListarVeiculosValidator : AbstractValidator<ListarVeiculosRequest>
{
    public ListarVeiculosValidator()
    {
        RuleFor(filtro => filtro.Tipo).IsInEnum();
        RuleFor(filtro => filtro.Status).IsInEnum();
        RuleFor(filtro => filtro.Pagina).InclusiveBetween(1, Paginacao.PaginaMaxima);
        RuleFor(filtro => filtro.TamanhoPagina).InclusiveBetween(1, Paginacao.TamanhoMaximo);
    }
}
