using FluentValidation;

namespace FreteHub.Cargas.Features.PublicarCarga;

public sealed class JanelaDeColetaValidator : AbstractValidator<JanelaDeColetaRequest>
{
    public JanelaDeColetaValidator()
    {
        RuleFor(janela => janela.Inicio).NotNull();
        RuleFor(janela => janela.Fim).NotNull();
        RuleFor(janela => janela.Fim)
            .GreaterThan(janela => janela.Inicio)
            .WithMessage("O fim da janela deve ser depois do início.");
    }
}
