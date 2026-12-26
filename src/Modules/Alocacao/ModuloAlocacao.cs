using FreteHub.Alocacao.Domain;
using FreteHub.Alocacao.Domain.Score;
using FreteHub.Alocacao.Features.AlocarAutomaticamente;
using FreteHub.Alocacao.Features.AlocarCarga;
using FreteHub.Alocacao.Features.CancelarAlocacao;
using FreteHub.Alocacao.Features.ObterAlocacao;
using FreteHub.Alocacao.Features.RecomendarVeiculos;
using FreteHub.Alocacao.Infra;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace FreteHub.Alocacao;

public static class ModuloAlocacao
{
    public static IServiceCollection AddAlocacao(this IServiceCollection services) => services
        .AddDbContext<AlocacaoDbContext>((provedor, opcoes) => opcoes
            .UseNpgsql(
                provedor.GetRequiredService<IConfiguration>().GetConnectionString("FreteHub"),
                postgres => postgres.MigrationsHistoryTable("__ef_migrations_history", AlocacaoDbContext.Schema))
            .UseSnakeCaseNamingConvention())
        .AddScoped<IRepositorioDeAlocacoes, RepositorioDeAlocacoes>()
        .AddScoped<ILeituraParaRecomendacao, LeituraParaRecomendacao>()
        .AddRecomendacao();

    private static IServiceCollection AddRecomendacao(this IServiceCollection services)
    {
        services.AddSingleton<ICriterioDeScore, Proximidade>();
        services.AddSingleton<ICriterioDeScore, Aproveitamento>();
        services.AddSingleton<ICriterioDeScore, Equilibrio>();

        services.AddSingleton<IValidateOptions<OpcoesDeRecomendacao>, ValidadorDeOpcoesDeRecomendacao>();
        services.AddOptions<OpcoesDeRecomendacao>().BindConfiguration(OpcoesDeRecomendacao.Secao).ValidateOnStart();

        return services.AddSingleton(provedor => new MotorDeRecomendacao(
            provedor.GetServices<ICriterioDeScore>(),
            provedor.GetRequiredService<IOptions<OpcoesDeRecomendacao>>().Value.Pesos));
    }

    public static void MapAlocacao(this IEndpointRouteBuilder rotas)
    {
        var alocacoes = rotas.MapGroup("/alocacoes")
            .WithTags("Alocação")
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden);

        alocacoes.MapRecomendarVeiculos();
        alocacoes.MapAlocarCarga();
        alocacoes.MapAlocarAutomaticamente();
        alocacoes.MapCancelarAlocacao();
        alocacoes.MapObterAlocacao();
    }
}
