using FreteHub.Contracts.Comum;
using Serilog.Context;

namespace FreteHub.Api.Observabilidade;

/// <summary>Liga o que for executado a um identificador de correlação: tanto os logs quanto os eventos que forem gravados.</summary>
public static class EscopoDeCorrelacao
{
    /// <summary>Vale até o descarte ou até o fim do método assíncrono que o abriu.</summary>
    public static IDisposable Abrir(string? correlacaoId)
    {
        Correlacao.Atual = correlacaoId;

        return LogContext.PushProperty("CorrelacaoId", correlacaoId ?? "");
    }
}
