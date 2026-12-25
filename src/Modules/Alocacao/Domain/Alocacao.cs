using FreteHub.Contracts.Comum.Erros;

namespace FreteHub.Alocacao.Domain;

/// <summary>Reserva de um veículo para uma carga. Enquanto está ativa, ocupa peso e volume do veículo.</summary>
public sealed class Alocacao
{
    private Alocacao()
    {
    }

    public Guid Id { get; private init; }
    public Guid CargaId { get; private init; }
    public Guid VeiculoId { get; private init; }

    /// <summary>Ordem desta alocação entre as da mesma carga. Permite a quem recebe os eventos saber qual é a mais nova.</summary>
    public int Numero { get; private init; }

    /// <summary>O que foi reservado. É exatamente o que será devolvido ao veículo.</summary>
    public Medida Reservado { get; private init; } = null!;

    public StatusDaAlocacao Status { get; private set; }
    public DateTimeOffset CriadaEm { get; private init; }
    public DateTimeOffset? FinalizadaEm { get; private set; }

    public static Alocacao Reservar(Carga carga, Veiculo veiculo, DateTimeOffset agora)
    {
        var numero = carga.NumerarNovaAlocacao();
        veiculo.Reservar(carga);

        return new Alocacao
        {
            Id = Guid.CreateVersion7(agora),
            CargaId = carga.Id,
            VeiculoId = veiculo.Id,
            Numero = numero,
            Reservado = carga.Medida,
            Status = StatusDaAlocacao.Ativa,
            CriadaEm = agora
        };
    }

    /// <summary>O operador desistiu, ou a carga foi cancelada.</summary>
    /// <returns>Falso quando a alocação já estava cancelada e nada mudou.</returns>
    public bool Cancelar(Veiculo veiculo, DateTimeOffset agora)
    {
        if (Status == StatusDaAlocacao.Cancelada)
        {
            return false;
        }

        if (Status == StatusDaAlocacao.Encerrada)
        {
            throw new RegraDeNegocioException("A carga já foi entregue: a alocação não pode mais ser cancelada.");
        }

        Finalizar(StatusDaAlocacao.Cancelada, veiculo, agora);
        return true;
    }

    /// <summary>A carga foi entregue.</summary>
    public void Encerrar(Veiculo veiculo, DateTimeOffset agora)
    {
        if (Status == StatusDaAlocacao.Ativa)
        {
            Finalizar(StatusDaAlocacao.Encerrada, veiculo, agora);
        }
    }

    // Único caminho que devolve capacidade, qualquer que seja o motivo.
    private void Finalizar(StatusDaAlocacao status, Veiculo veiculo, DateTimeOffset agora)
    {
        if (veiculo.Id != VeiculoId)
        {
            throw new ArgumentException("A capacidade só pode ser devolvida ao veículo desta alocação.", nameof(veiculo));
        }

        veiculo.Liberar(Reservado);
        Status = status;
        FinalizadaEm = agora;
    }
}
