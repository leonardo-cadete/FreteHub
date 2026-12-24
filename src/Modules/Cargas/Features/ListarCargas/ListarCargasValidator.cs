using FluentValidation;
using FreteHub.Contracts.Comum;

namespace FreteHub.Cargas.Features.ListarCargas;

public sealed class ListarCargasValidator : AbstractValidator<ListarCargasRequest>
{
    public ListarCargasValidator()
    {
        RuleFor(filtro => filtro.Status).IsInEnum();
        RuleFor(filtro => filtro.Ate)
            .GreaterThanOrEqualTo(filtro => filtro.De)
            .When(filtro => filtro.De is not null)
            .WithMessage("O fim do período não pode ser antes do início.");
        RuleFor(filtro => filtro.Pagina).InclusiveBetween(1, Paginacao.PaginaMaxima);
        RuleFor(filtro => filtro.TamanhoPagina).InclusiveBetween(1, Paginacao.TamanhoMaximo);
    }
}
