using Asp.Versioning;
using Microsoft.OpenApi;

namespace FreteHub.Api.Documentacao;

public static class ConfiguracaoDaApi
{
    private const string EsquemaBearer = "Bearer";

    /// <summary>
    /// A versão vem por cabeçalho ou query string e, quando ausente, vale a 1.
    /// Assim as rotas ficam como no contrato (/cargas, e não /v1/cargas).
    /// </summary>
    public static IServiceCollection AddVersionamento(this IServiceCollection services)
    {
        services
            .AddApiVersioning(opcoes =>
            {
                opcoes.DefaultApiVersion = new ApiVersion(1);
                opcoes.AssumeDefaultVersionWhenUnspecified = true;
                opcoes.ReportApiVersions = true;
                opcoes.ApiVersionReader = ApiVersionReader.Combine(
                    new HeaderApiVersionReader("X-Api-Version"),
                    new QueryStringApiVersionReader("api-version"));
            })
            .AddApiExplorer(opcoes => opcoes.GroupNameFormat = "'v'V");

        return services;
    }

    public static IServiceCollection AddDocumentacao(this IServiceCollection services) => services.AddSwaggerGen(opcoes =>
    {
        opcoes.SwaggerDoc("v1", new OpenApiInfo
        {
            Title = "FreteHub",
            Version = "v1",
            Description = "Publica cargas, gerencia frota e recomenda o melhor veículo para cada carga."
        });

        opcoes.AddSecurityDefinition(EsquemaBearer, new OpenApiSecurityScheme
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            Description = "Token obtido em POST /auth/token."
        });

        opcoes.AddSecurityRequirement(documento => new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference(EsquemaBearer, documento)] = []
        });
    });
}
