using System.Text.RegularExpressions;
using Serilog.Context;

namespace FreteHub.Api.Observabilidade;

/// <summary>
/// Dá a cada requisição um identificador de correlação, presente em todos os logs e devolvido na resposta.
/// Quem chama pode enviar o próprio identificador para seguir uma operação entre sistemas.
/// </summary>
public sealed partial class CorrelacaoMiddleware(RequestDelegate proximo)
{
    public const string Cabecalho = "X-Correlation-Id";

    public async Task InvokeAsync(HttpContext contexto)
    {
        var recebido = contexto.Request.Headers[Cabecalho].ToString();
        var correlacaoId = FormatoAceito().IsMatch(recebido) ? recebido : Guid.NewGuid().ToString("N");

        contexto.TraceIdentifier = correlacaoId;
        contexto.Response.Headers[Cabecalho] = correlacaoId;

        using (LogContext.PushProperty("CorrelacaoId", correlacaoId))
        {
            await proximo(contexto);
        }
    }

    // O valor vai para o log: aceitar qualquer texto permitiria forjar linhas de log.
    [GeneratedRegex(@"\A[A-Za-z0-9\-_]{1,64}\z")]
    private static partial Regex FormatoAceito();
}
