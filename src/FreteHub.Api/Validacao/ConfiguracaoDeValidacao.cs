using System.Globalization;
using System.Reflection;
using FluentValidation;

namespace FreteHub.Api.Validacao;

public static class ConfiguracaoDeValidacao
{
    public static IServiceCollection AddValidacao(this IServiceCollection services, params Assembly[] assemblies)
    {
        // Mensagens sempre em português, qualquer que seja o idioma do servidor.
        ValidatorOptions.Global.LanguageManager.Culture = CultureInfo.GetCultureInfo("pt-BR");

        return services.AddValidatorsFromAssemblies(assemblies);
    }
}
