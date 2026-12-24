using FluentValidation;
using FreteHub.Frota.Domain;

namespace FreteHub.Frota.Features.CadastrarVeiculo;

public sealed class CadastrarVeiculoValidator : AbstractValidator<CadastrarVeiculoRequest>
{
    public CadastrarVeiculoValidator()
    {
        RuleFor(veiculo => veiculo.Placa).Must(FormatoDePlaca.Aceita).WithMessage(FormatoDePlaca.Descricao);
        RuleFor(veiculo => veiculo.Tipo).IsInEnum();
        RuleFor(veiculo => veiculo.CapacidadePesoKg).GreaterThan(0).PrecisionScale(12, 3, ignoreTrailingZeros: true);
        RuleFor(veiculo => veiculo.CapacidadeVolumeM3).GreaterThan(0).PrecisionScale(12, 3, ignoreTrailingZeros: true);
        RuleFor(veiculo => veiculo.Latitude).NotNull().InclusiveBetween(-90, 90);
        RuleFor(veiculo => veiculo.Longitude).NotNull().InclusiveBetween(-180, 180);
    }
}
