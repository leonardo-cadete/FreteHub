using System.Reflection;
using System.Security.Claims;
using FluentValidation;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace FreteHub.Testes.Integracao;

/// <summary>
/// O filtro de validação ignora em silêncio a entrada que não tem validador.
/// Este teste transforma esse esquecimento em falha.
/// </summary>
public class ValidacaoDasEntradasTestes(WebApplicationFactory<Program> api) : IClassFixture<WebApplicationFactory<Program>>
{
    // Guid é o identificador na rota: se o formato estiver errado, o próprio ASP.NET recusa.
    private static readonly Type[] DispensadosDeValidador = [typeof(Guid), typeof(CancellationToken), typeof(ClaimsPrincipal)];

    [Fact]
    public void Toda_entrada_da_api_tem_validador()
    {
        var servicos = api.Services.GetRequiredService<IServiceProviderIsService>();

        var entradas = api.Services.GetRequiredService<EndpointDataSource>().Endpoints
            .OfType<RouteEndpoint>()
            .SelectMany(EntradasDoEndpoint)
            .Where(entrada => !DispensadosDeValidador.Contains(entrada.Tipo) && !servicos.IsService(entrada.Tipo))
            .ToArray();

        var semValidador = entradas
            .Where(entrada => !servicos.IsService(typeof(IValidator<>).MakeGenericType(entrada.Tipo)))
            .Select(entrada => $"{entrada.Rota}: falta um validador para {entrada.Tipo.Name}")
            .ToArray();

        Assert.NotEmpty(entradas);
        Assert.True(semValidador.Length == 0, string.Join(Environment.NewLine, semValidador));
    }

    private static IEnumerable<(string Rota, Type Tipo)> EntradasDoEndpoint(RouteEndpoint endpoint) =>
        endpoint.Metadata.GetMetadata<MethodInfo>()?.GetParameters()
            .Select(parametro => (endpoint.DisplayName ?? endpoint.RoutePattern.RawText!, parametro.ParameterType))
        ?? [];
}
