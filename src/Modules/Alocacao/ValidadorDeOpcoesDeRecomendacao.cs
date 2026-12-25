using FreteHub.Alocacao.Domain.Score;
using Microsoft.Extensions.Options;

namespace FreteHub.Alocacao;

/// <summary>Impede a API de subir com um critério sem peso ou com o nome de um critério escrito errado.</summary>
internal sealed class ValidadorDeOpcoesDeRecomendacao(IEnumerable<ICriterioDeScore> criterios) : IValidateOptions<OpcoesDeRecomendacao>
{
    public ValidateOptionsResult Validate(string? name, OpcoesDeRecomendacao opcoes)
    {
        const string pesos = $"{OpcoesDeRecomendacao.Secao}:{nameof(opcoes.Pesos)}";
        var nomes = criterios.Select(criterio => criterio.Nome).ToHashSet(StringComparer.OrdinalIgnoreCase);

        string[] erros =
        [
            .. nomes.Where(nome => !opcoes.Pesos.ContainsKey(nome)).Select(nome => $"Informe {pesos}:{nome}."),
            .. opcoes.Pesos.Keys.Where(nome => !nomes.Contains(nome)).Select(nome => $"{pesos}:{nome} não corresponde a nenhum critério."),
            .. opcoes.Pesos.Where(peso => peso.Value < 0).Select(peso => $"{pesos}:{peso.Key} não pode ser negativo."),
            .. opcoes.Pesos.Values.Any(peso => peso > 0) ? Array.Empty<string>() : [$"{pesos} precisa de ao menos um peso maior que zero."]
        ];

        return erros.Length == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(erros);
    }
}
