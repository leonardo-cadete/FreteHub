namespace FreteHub.Api.Erros;

public static class ConfiguracaoDeErros
{
    public static IServiceCollection AddTratamentoDeErros(this IServiceCollection services)
    {
        services.AddExceptionHandler<TratadorGlobalDeErros>();
        services.AddProblemDetails(opcoes => opcoes.CustomizeProblemDetails = contexto =>
        {
            TraducaoDoFramework.Traduzir(contexto.ProblemDetails);
            contexto.ProblemDetails.Extensions["correlacaoId"] = contexto.HttpContext.TraceIdentifier;
        });

        // Sem isto, corpo ilegível vira um 400 vazio fora do ambiente de desenvolvimento.
        services.Configure<RouteHandlerOptions>(opcoes => opcoes.ThrowOnBadRequest = true);

        return services;
    }

    public static IApplicationBuilder UseTratamentoDeErros(this IApplicationBuilder app) => app
        .Use((contexto, proximo) =>
        {
            // A API só fala JSON. Sem isto, quem pede outro formato recebe o erro sem corpo, ou um 500 no lugar dele.
            contexto.Request.Headers.Accept = "application/json";
            return proximo(contexto);
        })
        .UseExceptionHandler()
        .UseStatusCodePages();
}
