using FreteHub.Frota.Infra;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FreteHub.Frota;

public static class ModuloFrota
{
    public static IServiceCollection AddFrota(this IServiceCollection services) => services
        .AddDbContext<FrotaDbContext>((provedor, opcoes) => opcoes
            .UseNpgsql(
                provedor.GetRequiredService<IConfiguration>().GetConnectionString("FreteHub"),
                postgres => postgres.MigrationsHistoryTable("__ef_migrations_history", FrotaDbContext.Schema))
            .UseSnakeCaseNamingConvention());
}
