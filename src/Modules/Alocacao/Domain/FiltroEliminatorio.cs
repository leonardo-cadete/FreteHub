using System.Linq.Expressions;

namespace FreteHub.Alocacao.Domain;

/// <summary>
/// Condição sem a qual o veículo não pode levar a carga. É uma expressão para ter uma só definição e dois usos:
/// virar SQL ao procurar candidatos e ser conferida em memória no momento da reserva.
/// </summary>
public sealed record FiltroEliminatorio(MotivoDeEliminacao Motivo, Expression<Func<Veiculo, bool>> Condicao)
{
    /// <summary>Os filtros, na ordem em que são aplicados.</summary>
    public static IReadOnlyList<FiltroEliminatorio> Para(Carga carga)
    {
        var tipos = Compatibilidade.VeiculosPara(carga.Tipo);
        var (pesoKg, volumeM3) = carga.Medida;

        return
        [
            new(MotivoDeEliminacao.Inativo, veiculo => veiculo.Ativo),
            new(MotivoDeEliminacao.TipoIncompativel, veiculo => tipos.Contains(veiculo.Tipo)),
            // Escrita sobre o espaço livre porque é ele que está no índice ix_veiculos_capacidade_livre.
            new(MotivoDeEliminacao.SemCapacidade, veiculo =>
                veiculo.Capacidade.PesoKg - veiculo.Reservado.PesoKg >= pesoKg
                && veiculo.Capacidade.VolumeM3 - veiculo.Reservado.VolumeM3 >= volumeM3)
        ];
    }

    // Interpretada, e não compilada: é usada uma vez só, com o veículo bloqueado, e compilar demoraria mais.
    public bool Aprova(Veiculo veiculo) => Condicao.Compile(preferInterpretation: true)(veiculo);
}
