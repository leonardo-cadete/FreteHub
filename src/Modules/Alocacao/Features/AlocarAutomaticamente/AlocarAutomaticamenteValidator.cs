using FluentValidation;

namespace FreteHub.Alocacao.Features.AlocarAutomaticamente;

public sealed class AlocarAutomaticamenteValidator : AbstractValidator<AlocarAutomaticamenteRequest>
{
    public AlocarAutomaticamenteValidator() => RuleFor(alocacao => alocacao.CargaId).NotEmpty();
}
