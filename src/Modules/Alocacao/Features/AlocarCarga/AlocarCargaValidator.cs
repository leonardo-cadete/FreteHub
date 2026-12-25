using FluentValidation;

namespace FreteHub.Alocacao.Features.AlocarCarga;

public sealed class AlocarCargaValidator : AbstractValidator<AlocarCargaRequest>
{
    public AlocarCargaValidator()
    {
        RuleFor(alocacao => alocacao.CargaId).NotEmpty();
        RuleFor(alocacao => alocacao.VeiculoId).NotEmpty();
    }
}
