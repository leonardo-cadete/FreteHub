using FluentValidation;

namespace FreteHub.Alocacao.Features.RecomendarVeiculos;

public sealed class RecomendarVeiculosValidator : AbstractValidator<RecomendarVeiculosRequest>
{
    private const int TopMaximo = 50;

    public RecomendarVeiculosValidator()
    {
        RuleFor(filtro => filtro.CargaId).NotEmpty();
        RuleFor(filtro => filtro.Top).InclusiveBetween(1, TopMaximo);
    }
}
