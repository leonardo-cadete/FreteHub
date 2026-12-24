using FreteHub.Contracts.Eventos.Cargas;

namespace FreteHub.Alocacao.Domain;

/// <summary>Carga como a Alocação a enxerga: uma cópia local, com o que importa para escolher um veículo.</summary>
public sealed class Carga
{
    private Carga()
    {
    }

    public Guid Id { get; private init; }
    public TipoDeCarga Tipo { get; private init; }
    public Medida Medida { get; private init; } = null!;
    public Coordenada Origem { get; private init; } = null!;

    /// <summary>Cancelada ou entregue: não volta a ser elegível.</summary>
    public bool Encerrada { get; private set; }

    public static Carga De(RetratoDaCarga retrato) => new()
    {
        Id = retrato.CargaId,
        Tipo = retrato.Tipo,
        Medida = new Medida(retrato.PesoKg, retrato.VolumeM3),
        Origem = new Coordenada(retrato.OrigemLatitude, retrato.OrigemLongitude)
    };

    public void Encerrar() => Encerrada = true;
}
