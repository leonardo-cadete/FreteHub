using FreteHub.Frota.Features.AlterarVeiculo;
using FreteHub.Frota.Features.CadastrarVeiculo;
using FreteHub.Frota.Features.InativarVeiculo;
using FreteHub.Frota.Features.ListarVeiculos;
using FreteHub.Frota.Features.ObterVeiculo;
using FreteHub.Frota.Infra;
using FreteHub.Frota.Infra.Seed;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FreteHub.Frota;

public static class ModuloFrota
{
    public static IServiceCollection AddFrota(this IServiceCollection services) => services
        .AddDbContext<FrotaDbContext>((provedor, opcoes) =>
        {
            var configuracao = provedor.GetRequiredService<IConfiguration>();
            var relogio = provedor.GetRequiredService<TimeProvider>();

            opcoes
                .UseNpgsql(
                    configuracao.GetConnectionString("FreteHub"),
                    postgres => postgres.MigrationsHistoryTable("__ef_migrations_history", FrotaDbContext.Schema))
                .UseSnakeCaseNamingConvention();

            // Dados de demonstração, carregados pelo EF logo depois das migrations.
            if (configuracao.GetValue<bool>("Seed"))
            {
                opcoes.UseAsyncSeeding((contexto, _, cancellationToken) =>
                    SeedDaFrota.CarregarAsync(contexto, relogio, cancellationToken));
            }
        });

    public static void MapFrota(this IEndpointRouteBuilder rotas)
    {
        var veiculos = rotas.MapGroup("/frota/veiculos")
            .WithTags("Frota")
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .ProducesProblem(StatusCodes.Status403Forbidden);

        veiculos.MapCadastrarVeiculo();
        veiculos.MapAlterarVeiculo();
        veiculos.MapInativarVeiculo();
        veiculos.MapObterVeiculo();
        veiculos.MapListarVeiculos();
    }
}
