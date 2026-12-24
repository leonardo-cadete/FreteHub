using FreteHub.Contracts.Eventos.Frota;

namespace FreteHub.Alocacao.Domain;

/// <summary>Veículo como a Alocação o enxerga: uma cópia local, mantida pelos eventos da Frota.</summary>
public sealed class Veiculo
{
    private Veiculo()
    {
    }

    public Guid Id { get; private init; }

    /// <summary>Versão do último retrato aplicado.</summary>
    public int Versao { get; private set; }

    public TipoDeVeiculo Tipo { get; private set; }
    public Medida Capacidade { get; private set; } = null!;
    public Coordenada Posicao { get; private set; } = null!;
    public bool Ativo { get; private set; }

    public static Veiculo De(RetratoDoVeiculo retrato)
    {
        var veiculo = new Veiculo { Id = retrato.VeiculoId };
        veiculo.Atualizar(retrato);

        return veiculo;
    }

    /// <summary>
    /// Aplica o que a Frota informou. O retrato é completo, então basta ficar com o de maior versão:
    /// os repetidos e os atrasados são ignorados.
    /// </summary>
    public void Atualizar(RetratoDoVeiculo retrato)
    {
        if (retrato.Versao <= Versao)
        {
            return;
        }

        Versao = retrato.Versao;
        Tipo = retrato.Tipo;
        Capacidade = new Medida(retrato.CapacidadePesoKg, retrato.CapacidadeVolumeM3);
        Posicao = new Coordenada(retrato.Latitude, retrato.Longitude);
        Ativo = retrato.Ativo;
    }
}
