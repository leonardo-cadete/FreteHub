namespace FreteHub.Alocacao.Domain.Score;

/// <summary>
/// Um motivo para preferir um veículo a outro.
/// Para criar um critério: uma classe nova, o registro dela em ModuloAlocacao e um peso na configuração, com o mesmo nome.
/// </summary>
public interface ICriterioDeScore
{
    string Nome { get; }

    Avaliacao Avaliar(Carga carga, Candidato candidato);
}
