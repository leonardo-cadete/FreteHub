using System.Text.Json;
using System.Text.Json.Serialization;

namespace FreteHub.Api.Documentacao;

public static class ConfiguracaoDeJson
{
    /// <summary>
    /// Enums trafegam pelo nome. O Swashbuckle lê as opções do MVC, e não as da Minimal API:
    /// sem configurar as duas, o Swagger anunciaria números que a API recusa.
    /// </summary>
    public static IServiceCollection AddFormatoJson(this IServiceCollection services) => services
        .ConfigureHttpJsonOptions(opcoes => UsarEnumsPorNome(opcoes.SerializerOptions))
        .Configure<Microsoft.AspNetCore.Mvc.JsonOptions>(opcoes => UsarEnumsPorNome(opcoes.JsonSerializerOptions));

    private static void UsarEnumsPorNome(JsonSerializerOptions opcoes) =>
        opcoes.Converters.Add(new JsonStringEnumConverter(allowIntegerValues: false));
}
