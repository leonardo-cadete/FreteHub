using System.Net;
using FreteHub.Testes.Integracao.Infra;

namespace FreteHub.Testes.Integracao.Frota;

/// <summary>Payload de um veículo válido. Cada teste muda só o campo que interessa.</summary>
public sealed record VeiculoDeTeste
{
    public string Placa { get; init; } = Placas.Nova();
    public string Tipo { get; init; } = "Sider";
    public decimal CapacidadePesoKg { get; init; } = 10_000;
    public decimal CapacidadeVolumeM3 { get; init; } = 50;
    public double? Latitude { get; init; } = -23.55;
    public double? Longitude { get; init; } = -46.63;

    public async Task<Guid> CadastrarAsync(HttpClient transportadora)
    {
        var veiculo = await transportadora.PostarAsync("/frota/veiculos", this).LerAsync(HttpStatusCode.Created);

        return veiculo.GetProperty("id").GetGuid();
    }
}
