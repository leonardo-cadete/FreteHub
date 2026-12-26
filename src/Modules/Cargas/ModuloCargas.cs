using Dapper;
using FreteHub.Cargas.Domain;
using FreteHub.Cargas.Features.CancelarCarga;
using FreteHub.Cargas.Features.EntregarCarga;
using FreteHub.Cargas.Features.ListarCargas;
using FreteHub.Cargas.Features.ObterCarga;
using FreteHub.Cargas.Features.PublicarCarga;
using FreteHub.Cargas.Infra;
using FreteHub.Cargas.Infra.Seed;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FreteHub.Cargas;

public static class ModuloCargas
{
    public static IServiceCollection AddCargas(this IServiceCollection services)
    {
        // Vale para o processo inteiro: o Dapper não guarda conversores por conexão.
        SqlMapper.AddTypeHandler(new DataEmUtc());

        return services
            .AddDbContext<CargasDbContext>((provedor, opcoes) =>
            {
                var configuracao = provedor.GetRequiredService<IConfiguration>();
                var relogio = provedor.GetRequiredService<TimeProvider>();

                opcoes
                    .UseNpgsql(
                        configuracao.GetConnectionString("FreteHub"),
                        postgres => postgres.MigrationsHistoryTable("__ef_migrations_history", CargasDbContext.Schema))
                    .UseSnakeCaseNamingConvention();

                // Dados de demonstração, carregados pelo EF logo depois das migrations.
                if (configuracao.GetValue<bool>("Seed"))
                {
                    opcoes.UseAsyncSeeding((contexto, _, cancellationToken) =>
                        SeedDeCargas.CarregarAsync(contexto, relogio, cancellationToken));
                }
            })
            .AddScoped<IRepositorioDeCargas, RepositorioDeCargas>();
    }

    public static void MapCargas(this IEndpointRouteBuilder rotas)
    {
        var cargas = rotas.MapGroup("/cargas")
            .WithTags("Cargas")
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden);

        cargas.MapPublicarCarga();
        cargas.MapCancelarCarga();
        cargas.MapEntregarCarga();
        cargas.MapObterCarga();
        cargas.MapListarCargas();
    }
}
