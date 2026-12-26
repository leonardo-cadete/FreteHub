using FreteHub.Cargas;
using FreteHub.Cargas.Infra;
using FreteHub.Contracts.Eventos.Cargas;
using FreteHub.Contracts.Eventos.Frota;
using FreteHub.Frota;
using FreteHub.Frota.Domain;
using FreteHub.Frota.Infra;
using FreteHub.Testes.Integracao.Infra;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FreteHub.Testes.Integracao;

public class SeedTestes(FreteHubApi api)
{
    [Fact]
    public async Task Subir_duas_vezes_carrega_a_demonstracao_uma_so_vez()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        await using var instancia = await api.CriarBancoIsoladoAsync("seed", servicos => servicos.AddFrota().AddCargas(), comSeed: true);
        await using var escopo = instancia.CreateAsyncScope();
        var frota = escopo.ServiceProvider.GetRequiredService<FrotaDbContext>();
        var cargas = escopo.ServiceProvider.GetRequiredService<CargasDbContext>();

        for (var subida = 0; subida < 2; subida++)
        {
            await frota.Database.MigrateAsync(cancellationToken);
            await cargas.Database.MigrateAsync(cancellationToken);
        }

        Assert.Equal(5_000, await frota.Veiculos.CountAsync(cancellationToken));
        Assert.Equal(5_000, await frota.Outbox.CountAsync(mensagem => mensagem.Tipo == nameof(VeiculoCadastrado), cancellationToken));
        Assert.Equal(10, await cargas.Cargas.CountAsync(cancellationToken));
        Assert.Equal(10, await cargas.Outbox.CountAsync(mensagem => mensagem.Tipo == nameof(CargaPublicada), cancellationToken));

        var veiculos = await frota.Veiculos.AsNoTracking().ToListAsync(cancellationToken);
        Assert.All(veiculos, veiculo => Assert.True(FormatoDePlaca.Aceita(veiculo.Placa)));
        Assert.Equal(4, veiculos.Select(veiculo => veiculo.Tipo).Distinct().Count());
        Assert.Contains(veiculos, veiculo => veiculo.Status == StatusDoVeiculo.Inativo);
    }
}
