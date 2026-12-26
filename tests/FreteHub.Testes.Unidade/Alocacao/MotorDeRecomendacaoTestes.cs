using FreteHub.Alocacao.Domain;
using FreteHub.Alocacao.Domain.Score;
using static FreteHub.Testes.Unidade.Alocacao.Exemplos;

namespace FreteHub.Testes.Unidade.Alocacao;

public class MotorDeRecomendacaoTestes
{
    private static readonly Guid A = new("00000000-0000-0000-0000-00000000000a");
    private static readonly Guid B = new("00000000-0000-0000-0000-00000000000b");
    private static readonly Guid C = new("f0000000-0000-0000-0000-000000000001");

    [Fact]
    public async Task Caso_fixo_com_os_tres_criterios_do_enunciado()
    {
        var motor = new MotorDeRecomendacao(
            [new Proximidade(), new Aproveitamento(), new Equilibrio()],
            new Dictionary<string, decimal> { ["Proximidade"] = 40, ["Aproveitamento"] = 35, ["Equilibrio"] = 25 });
        var candidato = Candidato(pesoKg: 10_000, volumeM3: 50, latitude: -13.54);

        var recomendacao = Assert.Single(await motor.EscolherAsync(
            Carga(pesoKg: 8_000, volumeM3: 10), EmFluxo(candidato), 5, TestContext.Current.CancellationToken));

        Assert.Equal(
            [new("Proximidade", 40, 77.76m), new("Aproveitamento", 35, 80), new("Equilibrio", 25, 40)],
            recomendacao.Criterios);

        // (40 x 77,76 + 35 x 80 + 25 x 40) / 100
        Assert.Equal(69.10m, recomendacao.Nota);
        Assert.Equal(
            "Está a 111 km da origem. Com a carga, fica 80% ocupado. Usa 80% do peso e 20% do volume.",
            recomendacao.Justificativa);
    }

    [Fact]
    public async Task Devolve_so_os_melhores_do_maior_para_o_menor()
    {
        var melhores = await EscolherAsync(2, id => id == A ? 10 : id == B ? 90 : 50, A, B, C);

        Assert.Equal([B, C], melhores);
    }

    [Fact]
    public async Task Empate_fica_com_o_menor_id_em_qualquer_ordem_de_leitura()
    {
        Assert.Equal([A, B], await EscolherAsync(2, _ => 50, C, B, A));
        Assert.Equal([A, B], await EscolherAsync(2, _ => 50, A, B, C));
    }

    [Fact]
    public async Task Diferenca_que_some_no_arredondamento_e_empate()
    {
        Assert.Equal([A, B], await EscolherAsync(2, id => id == B ? 50.001m : 50, B, A));
    }

    [Fact]
    public async Task Criterio_novo_entra_na_media_sem_mudar_o_motor()
    {
        var motor = new MotorDeRecomendacao(
            [new CriterioFixo("Antigo", _ => 100), new CriterioFixo("Novo", _ => 0)],
            new Dictionary<string, decimal> { ["Antigo"] = 1, ["Novo"] = 3 });

        var recomendacao = Assert.Single(await motor.EscolherAsync(Carga(), EmFluxo(Candidato()), 5, TestContext.Current.CancellationToken));

        Assert.Equal(25, recomendacao.Nota);
        Assert.Equal("Antigo explicado. Novo explicado.", recomendacao.Justificativa);
    }

    private static async Task<IEnumerable<Guid>> EscolherAsync(int quantos, Func<Guid, decimal> nota, params Guid[] ids)
    {
        var motor = new MotorDeRecomendacao([new CriterioFixo("Fixo", nota)], new Dictionary<string, decimal> { ["Fixo"] = 1 });
        var candidatos = ids.Select(id => Candidato(id: id)).ToArray();

        return (await motor.EscolherAsync(Carga(), EmFluxo(candidatos), quantos, TestContext.Current.CancellationToken))
            .Select(recomendacao => recomendacao.VeiculoId);
    }

    private static IAsyncEnumerable<Candidato> EmFluxo(params Candidato[] candidatos) => candidatos.ToAsyncEnumerable();
}
