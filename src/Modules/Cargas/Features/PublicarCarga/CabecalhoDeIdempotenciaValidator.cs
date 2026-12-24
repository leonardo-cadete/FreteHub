using FluentValidation;

namespace FreteHub.Cargas.Features.PublicarCarga;

public sealed class CabecalhoDeIdempotenciaValidator : AbstractValidator<CabecalhoDeIdempotencia>
{
    public CabecalhoDeIdempotenciaValidator() =>
        RuleFor(cabecalho => cabecalho.IdempotencyKey).NotEmpty().MaximumLength(200);
}
