using FluentValidation;

namespace FreteHub.Cargas.Features.PublicarCarga;

public sealed class LocalValidator : AbstractValidator<LocalRequest>
{
    public LocalValidator()
    {
        RuleFor(local => local.Cidade)
            .NotEmpty()
            .MaximumLength(100)
            .Must(cidade => cidade?.Any(char.IsControl) != true).WithMessage("A cidade tem caracteres inválidos.");
        RuleFor(local => local.Latitude).NotNull().InclusiveBetween(-90, 90);
        RuleFor(local => local.Longitude).NotNull().InclusiveBetween(-180, 180);
    }
}
