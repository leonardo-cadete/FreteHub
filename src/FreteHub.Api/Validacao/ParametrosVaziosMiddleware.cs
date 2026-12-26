using Microsoft.Extensions.Primitives;

namespace FreteHub.Api.Validacao;

/// <summary>
/// Trata um filtro vazio, como em <c>?tipo=&amp;status=Ativo</c>, como não informado.
/// O ASP.NET tentaria converter o texto vazio e recusaria a requisição.
/// </summary>
public sealed class ParametrosVaziosMiddleware(RequestDelegate proximo)
{
    public Task InvokeAsync(HttpContext contexto)
    {
        var parametros = contexto.Request.Query;

        if (parametros.Any(parametro => StringValues.IsNullOrEmpty(parametro.Value)))
        {
            contexto.Request.Query = new QueryCollection(parametros
                .Where(parametro => !StringValues.IsNullOrEmpty(parametro.Value))
                .ToDictionary(parametro => parametro.Key, parametro => parametro.Value, StringComparer.OrdinalIgnoreCase));
        }

        return proximo(contexto);
    }
}
