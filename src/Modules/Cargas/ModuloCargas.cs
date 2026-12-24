using FreteHub.Cargas.Infra;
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
            .UseSnakeCaseNamingConvention());
}
