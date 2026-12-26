using FreteHub.Alocacao.Domain;
using FreteHub.Alocacao.Domain.Score;

namespace FreteHub.Testes.Unidade.Alocacao;

/// <summary>Critério que dá a cada candidato a nota escolhida pelo teste.</summary>
public sealed class CriterioFixo(string nome, Func<Guid, decimal> nota) : ICriterioDeScore
{
    public string Nome => nome;

    public Avaliacao Avaliar(Carga carga, Candidato candidato) => new(nota(candidato.VeiculoId), $"{nome} explicado.");
}
