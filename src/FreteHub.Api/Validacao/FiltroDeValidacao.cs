using FluentValidation;

namespace FreteHub.Api.Validacao;

/// <summary>
/// Valida, antes do handler, todo argumento de endpoint que tenha um validador registrado.
/// Aplicado ao grupo raiz: basta a feature declarar o validador, sem ligar nada no endpoint.
/// </summary>
public static class FiltroDeValidacao
{
    public static EndpointFilterDelegate Criar(EndpointFilterFactoryContext endpoint, EndpointFilterDelegate proximo)
    {
        var registrados = endpoint.ApplicationServices.GetRequiredService<IServiceProviderIsService>();

        var validaveis = endpoint.MethodInfo.GetParameters()
            .Select((parametro, posicao) => (Posicao: posicao, Validador: typeof(IValidator<>).MakeGenericType(parametro.ParameterType)))
            .Where(argumento => registrados.IsService(argumento.Validador))
            .ToArray();

        if (validaveis.Length == 0)
        {
            return proximo;
        }

        return async contexto =>
        {
            foreach (var (posicao, tipoDoValidador) in validaveis)
            {
                var validador = (IValidator)contexto.HttpContext.RequestServices.GetRequiredService(tipoDoValidador);
                var resultado = await validador.ValidateAsync(
                    new ValidationContext<object?>(contexto.Arguments[posicao]),
                    contexto.HttpContext.RequestAborted);

                if (!resultado.IsValid)
                {
                    throw new ValidationException(resultado.Errors);
                }
            }

            return await proximo(contexto);
        };
    }
}
