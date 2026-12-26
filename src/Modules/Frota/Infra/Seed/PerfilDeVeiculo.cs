using FreteHub.Contracts.Eventos.Frota;

namespace FreteHub.Frota.Infra.Seed;

/// <summary>Faixa de capacidade comum em cada tipo de veículo, em toneladas e metros cúbicos.</summary>
internal sealed record PerfilDeVeiculo(TipoDeVeiculo Tipo, int MenorPesoT, int MaiorPesoT, int MenorVolumeM3, int MaiorVolumeM3)
{
    public static readonly PerfilDeVeiculo[] Todos =
    [
        new(TipoDeVeiculo.Bau, 4, 14, 20, 60),
        new(TipoDeVeiculo.Sider, 14, 28, 70, 110),
        new(TipoDeVeiculo.Graneleiro, 25, 37, 40, 70),
        new(TipoDeVeiculo.Refrigerado, 8, 26, 35, 85)
    ];
}
