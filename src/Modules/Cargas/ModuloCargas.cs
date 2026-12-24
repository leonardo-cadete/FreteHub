using FreteHub.Cargas.Domain;
using FreteHub.Cargas.Features.CancelarCarga;
using FreteHub.Cargas.Features.EntregarCarga;
using FreteHub.Cargas.Features.ListarCargas;
using FreteHub.Cargas.Features.ObterCarga;
using FreteHub.Cargas.Features.PublicarCarga;
using FreteHub.Cargas.Infra;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FreteHub.Cargas;

public static class ModuloCargas
{
    public static IServiceCollection AddCargas(this IServiceCollection services) => services
        .AddDbContext<CargasDbContext>((provedor, opcoes) => opcoes
            .UseNpgsql(
                provedor.GetRequiredService<IConfiguration>().GetConnectionString("FreteHub"),
                postgres => postgres.MigrationsHistoryTable("__ef_migrations_history", CargasDbContext.Schema))
            .UseSnakeCaseNamingConvention())
        .AddScoped<IRepositorioDeCargas, RepositorioDeCargas>();

    public static void MapCargas(this IEndpointRouteBuilder rotas)
    {
        var cargas = rotas.MapGroup("/cargas").WithTags("Cargas");

        cargas.MapPublicarCarga();
        cargas.MapCancelarCarga();
        cargas.MapEntregarCarga();
        cargas.MapObterCarga();
        cargas.MapListarCargas();
    }
}
