using FreteHub.Contracts.Comum.Erros;
using FreteHub.Contracts.Eventos.Frota;

namespace FreteHub.Alocacao.Domain;

/// <summary>
/// Veículo como a Alocação o enxerga. O cadastro é uma cópia local, mantida pelos eventos da Frota.
/// Já o que está reservado nasce aqui, e só muda por reserva e liberação.
/// </summary>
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

    /// <summary>Soma das alocações ativas.</summary>
    public Medida Reservado { get; private set; } = Medida.Zero;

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
    /// os repetidos e os atrasados são ignorados. A capacidade pode ficar abaixo do que já está reservado:
    /// as alocações ativas continuam, e o veículo só não recebe novas.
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

    /// <summary>Se a carga pode ser reservada agora. A resposta só continua valendo enquanto o veículo estiver bloqueado.</summary>
    public bool PodeLevar(Carga carga) => MotivoParaRecusar(carga) is null;

    /// <exception cref="RegraDeNegocioException">O veículo está inativo ou não serve para este tipo de carga.</exception>
    /// <exception cref="ConflitoException">Não há espaço, o que não se distingue de ter perdido uma disputa.</exception>
    public void Reservar(Carga carga)
    {
        switch (MotivoParaRecusar(carga))
        {
            case null:
                Reservado += carga.Medida;
                break;
            case MotivoDeEliminacao.SemCapacidade:
                throw new ConflitoException("O veículo não tem capacidade livre para esta carga.");
            case MotivoDeEliminacao.Inativo:
                throw new RegraDeNegocioException("O veículo está inativo.");
            default:
                throw new RegraDeNegocioException($"Um veículo {Tipo} não pode levar carga {carga.Tipo}.");
        }
    }

    public void Liberar(Medida medida) => Reservado -= medida;

    private MotivoDeEliminacao? MotivoParaRecusar(Carga carga) =>
        FiltroEliminatorio.Para(carga).FirstOrDefault(filtro => !filtro.Aprova(this))?.Motivo;
}
