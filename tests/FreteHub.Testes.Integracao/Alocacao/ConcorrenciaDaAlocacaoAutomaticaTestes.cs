using FreteHub.Alocacao;
using FreteHub.Alocacao.Domain;
using FreteHub.Alocacao.Domain.Score;
using FreteHub.Alocacao.Features.AlocarAutomaticamente;
using FreteHub.Alocacao.Infra;
using FreteHub.Contracts.Comum.Erros;
using FreteHub.Contracts.Eventos.Cargas;
using FreteHub.Contracts.Eventos.Frota;
using FreteHub.Testes.Integracao.Infra;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FreteHub.Testes.Integracao.Alocacao;

/// <summary>Em banco isolado: quem escolhe o veículo é a API, e ela poderia ocupar os dos outros testes.</summary>
public class ConcorrenciaDaAlocacaoAutomaticaTestes(FreteHubApi api)
{
    private const double Norte = -21.55;
    private const double Centro = -22.55;
    private const double Sul = -23.55;

    [Fact]
    public async Task Cinquenta_cargas_disputam_tres_veiculos_em_que_cabem_trinta()
    {
        Veiculo[] veiculos = [Veiculo(Norte), Veiculo(Centro), Veiculo(Sul)];

        // Metade prefere os veículos em uma ordem, e metade na ordem inversa. É assim que dois pedidos travariam um ao outro.
        var cargas = Enumerable.Range(0, 50).Select(i => Carga(i % 2 == 0 ? Norte : Sul)).ToArray();
        await using var instancia = await CriarInstanciaAsync("disputa_automatica", [.. veiculos, .. cargas]);

        var resultados = await Task.WhenAll(cargas.Select(carga => AlocarAsync(instancia, carga.Id)));

        Assert.Equal(30, resultados.Count(resultado => resultado is { Repetida: false }));
        Assert.Equal(20, resultados.Count(resultado => resultado is null));
        await using var escopo = instancia.CreateAsyncScope();
        var reservados = await escopo.ServiceProvider.GetRequiredService<AlocacaoDbContext>().Veiculos
            .Select(veiculo => veiculo.Reservado)
            .ToListAsync(TestContext.Current.CancellationToken);
        Assert.Equal(Enumerable.Repeat(new Medida(10_000, 50), 3), reservados);
    }

    [Fact]
    public async Task Mesmo_pedido_repetido_ao_mesmo_tempo_devolve_a_mesma_alocacao_a_todos()
    {
        var carga = Carga(Sul, pesoKg: 10_000);
        await using var instancia = await CriarInstanciaAsync("repeticao_automatica", [Veiculo(Sul), carga]);

        var resultados = await Task.WhenAll(Enumerable.Range(0, 20).Select(_ => AlocarAsync(instancia, carga.Id)));

        // O único veículo fica cheio na primeira. Quem chega depois não tem candidato, mas a carga está alocada.
        Assert.Single(resultados, resultado => resultado is { Repetida: false });
        Assert.Single(resultados.Select(resultado => resultado?.Alocacao.Id).Distinct());
    }

    private static Veiculo Veiculo(double latitude) =>
        FreteHub.Alocacao.Domain.Veiculo.De(new RetratoDoVeiculo(Guid.NewGuid(), 1, TipoDeVeiculo.Sider, 10_000, 50, latitude, -46.63, Ativo: true));

    private static Carga Carga(double latitude, decimal pesoKg = 1_000) =>
        FreteHub.Alocacao.Domain.Carga.De(new RetratoDaCarga(Guid.NewGuid(), TipoDeCarga.Seca, pesoKg, 5, latitude, -46.63));

    private async Task<ServiceProvider> CriarInstanciaAsync(string banco, object[] dados)
    {
        var instancia = await api.CriarBancoIsoladoAsync(banco, servicos => servicos.AddAlocacao());
        await using var escopo = instancia.CreateAsyncScope();
        var contexto = escopo.ServiceProvider.GetRequiredService<AlocacaoDbContext>();

        await contexto.Database.MigrateAsync(TestContext.Current.CancellationToken);
        contexto.AddRange(dados);
        await contexto.SaveChangesAsync(TestContext.Current.CancellationToken);

        return instancia;
    }

    /// <summary>Cada pedido tem o seu escopo, como em uma requisição.</summary>
    /// <returns>Nulo quando o pedido termina em conflito.</returns>
    private static async Task<AlocarAutomaticamenteResult?> AlocarAsync(ServiceProvider instancia, Guid cargaId)
    {
        await using var escopo = instancia.CreateAsyncScope();
        var servicos = escopo.ServiceProvider;
        var handler = new AlocarAutomaticamenteHandler(
            servicos.GetRequiredService<ILeituraParaRecomendacao>(),
            servicos.GetRequiredService<MotorDeRecomendacao>(),
            servicos.GetRequiredService<IRepositorioDeAlocacoes>(),
            servicos.GetRequiredService<TimeProvider>());

        try
        {
            return await handler.Handle(new AlocarAutomaticamenteCommand(cargaId), TestContext.Current.CancellationToken);
        }
        catch (ConflitoException)
        {
            return null;
        }
    }
}
