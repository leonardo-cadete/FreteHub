using FluentValidation;

namespace FreteHub.Api.Features.EmitirToken;

public sealed class EmitirTokenValidator : AbstractValidator<EmitirTokenCommand>
{
    public EmitirTokenValidator()
    {
        RuleFor(comando => comando.Login).NotEmpty();
        RuleFor(comando => comando.Senha).NotEmpty();
    }
}
