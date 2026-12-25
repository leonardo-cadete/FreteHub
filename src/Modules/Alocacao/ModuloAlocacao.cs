using FreteHub.Alocacao.Domain;
using FreteHub.Alocacao.Features.AlocarCarga;
using FreteHub.Alocacao.Features.CancelarAlocacao;
using FreteHub.Alocacao.Features.ObterAlocacao;
using FreteHub.Alocacao.Infra;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FreteHub.Alocacao;

public static class ModuloAlocacao
{
    public static IServiceCollection AddAlocacao(this IServiceCollection services) => services
        .AddDbContext<AlocacaoDbContext>((provedor, opcoes) => opcoes
            .UseNpgsql(
                provedor.GetRequiredService<IConfiguration>().GetConnectionString("FreteHub"),
                postgres => postgres.MigrationsHistoryTable("__ef_migrations_history", AlocacaoDbContext.Schema))
            .UseSnakeCaseNamingConvention())
        .AddScoped<IRepositorioDeAlocacoes, RepositorioDeAlocacoes>();

    public static void MapAlocacao(this IEndpointRouteBuilder rotas)
    {
        var alocacoes = rotas.MapGroup("/alocacoes").WithTags("Alocação");

        alocacoes.MapAlocarCarga();
        alocacoes.MapCancelarAlocacao();
        alocacoes.MapObterAlocacao();
    }
}
