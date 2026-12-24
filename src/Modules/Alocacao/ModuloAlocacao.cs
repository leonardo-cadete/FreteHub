using FreteHub.Alocacao.Infra;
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
            .UseSnakeCaseNamingConvention());
}
