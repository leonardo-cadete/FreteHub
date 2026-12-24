using FluentValidation;

namespace FreteHub.Cargas.Features.PublicarCarga;

public sealed class PublicarCargaValidator : AbstractValidator<PublicarCargaRequest>
{
    public PublicarCargaValidator()
    {
        RuleFor(carga => carga.Origem).NotNull().SetValidator(new LocalValidator());
        RuleFor(carga => carga.Destino).NotNull().SetValidator(new LocalValidator());
        RuleFor(carga => carga.Destino)
            .Must((carga, destino) => !FicamNoMesmoPonto(carga.Origem, destino))
            .When(carga => carga.Origem is not null && carga.Destino is not null)
            .WithMessage("O destino deve ser diferente da origem.");
        RuleFor(carga => carga.PesoKg).GreaterThan(0).PrecisionScale(12, 3, ignoreTrailingZeros: true);
        RuleFor(carga => carga.VolumeM3).GreaterThan(0).PrecisionScale(12, 3, ignoreTrailingZeros: true);
        RuleFor(carga => carga.Tipo).IsInEnum();
        RuleFor(carga => carga.JanelaDeColeta).NotNull().SetValidator(new JanelaDeColetaValidator());
    }

    // Coordenada ausente já tem o seu próprio erro.
    private static bool FicamNoMesmoPonto(LocalRequest origem, LocalRequest destino) =>
        origem.Latitude is not null
        && origem.Longitude is not null
        && (origem.Latitude, origem.Longitude) == (destino.Latitude, destino.Longitude);
}
