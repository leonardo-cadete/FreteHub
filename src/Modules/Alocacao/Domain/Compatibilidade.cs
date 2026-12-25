using FreteHub.Contracts.Eventos.Cargas;
using FreteHub.Contracts.Eventos.Frota;

namespace FreteHub.Alocacao.Domain;

public static class Compatibilidade
{
    public static IReadOnlyCollection<TipoDeVeiculo> VeiculosPara(TipoDeCarga carga) => carga switch
    {
        TipoDeCarga.Seca => [TipoDeVeiculo.Bau, TipoDeVeiculo.Sider, TipoDeVeiculo.Refrigerado],
        TipoDeCarga.Granel => [TipoDeVeiculo.Graneleiro],
        TipoDeCarga.Refrigerada => [TipoDeVeiculo.Refrigerado],
        _ => throw new ArgumentOutOfRangeException(nameof(carga), carga, "Tipo de carga sem veículo compatível definido.")
    };
}
