using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;

namespace FreteHub.Api.Erros;

/// <summary>Põe em português os erros que o ASP.NET responde sozinho, antes de chegar a uma feature.</summary>
public static class TraducaoDoFramework
{
    private const string ErroDeVersao = "https://docs.api-versioning.org/";

    public static void Traduzir(ProblemDetails problema)
    {
        if (problema.Type?.StartsWith(ErroDeVersao) == true)
        {
            (problema.Title, problema.Detail) = ("Versão da API inválida", "A versão disponível é a 1.");
            return;
        }

        // Título diferente do padrão é de quem já explicou o erro.
        if (problema.Status is not { } status || problema.Title != ReasonPhrases.GetReasonPhrase(status))
        {
            return;
        }

        (problema.Title, problema.Detail) = status switch
        {
            StatusCodes.Status401Unauthorized => ("Não autenticado", "Envie um token válido, obtido em POST /auth/token."),
            StatusCodes.Status403Forbidden => ("Sem permissão", "O seu papel não permite esta operação."),
            StatusCodes.Status404NotFound => ("Rota não encontrada", "Confira o endereço e o formato do identificador."),
            StatusCodes.Status405MethodNotAllowed => ("Método não permitido", "Esta rota existe, mas não aceita este método HTTP."),
            StatusCodes.Status415UnsupportedMediaType => ("Formato não aceito", "Envie o corpo como application/json."),
            _ => (problema.Title, problema.Detail)
        };
    }
}
