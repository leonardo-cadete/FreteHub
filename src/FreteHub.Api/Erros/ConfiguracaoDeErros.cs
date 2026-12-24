namespace FreteHub.Api.Erros;

public static class ConfiguracaoDeErros
{
    public static IServiceCollection AddTratamentoDeErros(this IServiceCollection services)
    {
        services.AddExceptionHandler<TratadorGlobalDeErros>();
        services.AddProblemDetails(opcoes => opcoes.CustomizeProblemDetails = contexto =>
            contexto.ProblemDetails.Extensions["correlacaoId"] = contexto.HttpContext.TraceIdentifier);

        // Sem isto, corpo ilegível vira um 400 vazio fora do ambiente de desenvolvimento.
        services.Configure<RouteHandlerOptions>(opcoes => opcoes.ThrowOnBadRequest = true);

        return services;
    }

    public static IApplicationBuilder UseTratamentoDeErros(this IApplicationBuilder app) => app
        .UseExceptionHandler()
        .UseStatusCodePages();
}
