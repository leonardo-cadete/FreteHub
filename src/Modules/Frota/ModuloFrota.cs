using FreteHub.Frota.Features.AlterarVeiculo;
using FreteHub.Frota.Features.CadastrarVeiculo;
using FreteHub.Frota.Features.InativarVeiculo;
using FreteHub.Frota.Features.ListarVeiculos;
using FreteHub.Frota.Features.ObterVeiculo;
using FreteHub.Frota.Infra;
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
        .AddDbContext<FrotaDbContext>((provedor, opcoes) => opcoes
            .UseNpgsql(
                provedor.GetRequiredService<IConfiguration>().GetConnectionString("FreteHub"),
                postgres => postgres.MigrationsHistoryTable("__ef_migrations_history", FrotaDbContext.Schema))
            .UseSnakeCaseNamingConvention());

    public static void MapFrota(this IEndpointRouteBuilder rotas)
    {
        var veiculos = rotas.MapGroup("/frota/veiculos").WithTags("Frota");

        veiculos.MapCadastrarVeiculo();
        veiculos.MapAlterarVeiculo();
        veiculos.MapInativarVeiculo();
        veiculos.MapObterVeiculo();
        veiculos.MapListarVeiculos();
    }
}
