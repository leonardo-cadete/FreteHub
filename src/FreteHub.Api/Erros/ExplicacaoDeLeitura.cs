using System.Text.Json;
using System.Text.RegularExpressions;

namespace FreteHub.Api.Erros;

/// <summary>
/// Diz, nos termos de quem chama, por que a requisição não pôde ser lida. O ASP.NET só informa isso em um texto em inglês,
/// com nomes de tipos internos. Se o texto mudar, a resposta fica genérica, mas continua sem expor nada.
/// </summary>
public static partial class ExplicacaoDeLeitura
{
    public static string Explicar(BadHttpRequestException erro)
    {
        if (erro.InnerException is JsonException json)
        {
            return json.Path is null or "" or "$"
                ? "O corpo da requisição não é um JSON válido."
                : $"O valor de {json.Path} não pôde ser lido.";
        }

        if (erro.Message.Contains("no body was provided"))
        {
            return "O corpo da requisição é obrigatório.";
        }

        if (ValorRecusado().Match(erro.Message) is { Success: true } recusado)
        {
            return $"O valor \"{recusado.Groups["valor"].Value}\" não é aceito em {Parametro(recusado)}.";
        }

        if (ParametroAusente().Match(erro.Message) is { Success: true } ausente)
        {
            return ausente.Groups["origem"].Value == "header"
                ? $"Informe o cabeçalho {Cabecalho(ausente)}."
                : $"Informe o parâmetro {Parametro(ausente)}.";
        }

        return "A requisição não pôde ser lida.";
    }

    private static string Parametro(Match texto) => JsonNamingPolicy.CamelCase.ConvertName(texto.Groups["nome"].Value);

    // IdempotencyKey no código é Idempotency-Key no HTTP.
    private static string Cabecalho(Match texto) => InicioDePalavra().Replace(texto.Groups["nome"].Value, "-");

    [GeneratedRegex("""^Failed to bind parameter ".* (?<nome>\w+)" from "(?<valor>.*)"\.$""", RegexOptions.Singleline)]
    private static partial Regex ValorRecusado();

    [GeneratedRegex("""^Required parameter ".* (?<nome>\w+)" was not provided from (?<origem>\w+)""")]
    private static partial Regex ParametroAusente();

    [GeneratedRegex("(?<=[a-z])(?=[A-Z])")]
    private static partial Regex InicioDePalavra();
}
