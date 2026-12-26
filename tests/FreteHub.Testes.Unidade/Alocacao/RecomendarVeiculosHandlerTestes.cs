using FreteHub.Alocacao.Domain;
using FreteHub.Alocacao.Domain.Score;
using FreteHub.Alocacao.Features.RecomendarVeiculos;
using FreteHub.Contracts.Comum.Erros;
using FreteHub.Contracts.Eventos.Frota;
using static FreteHub.Testes.Unidade.Alocacao.Exemplos;

namespace FreteHub.Testes.Unidade.Alocacao;

public class RecomendarVeiculosHandlerTestes
{
    private readonly Carga _carga = Carga(pesoKg: 5_000, volumeM3: 25);
    private readonly Dictionary<Guid, decimal> _notas = [];
    private readonly LeituraParaRecomendacaoEmMemoria _leitura;

    public RecomendarVeiculosHandlerTestes() => _leitura = new() { Cargas = [_carga] };

    [Fact]
    public async Task Veiculo_reprovado_em_varios_filtros_conta_so_no_primeiro()
    {
        _leitura.Veiculos.AddRange(
        [
            Veiculo(),
            Veiculo(ativo: false, tipo: TipoDeVeiculo.Graneleiro, pesoKg: 1),
            Veiculo(tipo: TipoDeVeiculo.Graneleiro, pesoKg: 1),
            Veiculo(tipo: TipoDeVeiculo.Graneleiro),
            Veiculo(pesoKg: 4_999),
            Veiculo(volumeM3: 24)
        ]);

        var resposta = await RecomendarAsync();

        Assert.Equal(6, resposta.VeiculosAnalisados);
        Assert.Equal(
            [new(MotivoDeEliminacao.Inativo, 1), new(MotivoDeEliminacao.TipoIncompativel, 2), new(MotivoDeEliminacao.SemCapacidade, 2)],
            resposta.Eliminados);
        Assert.Equal(1, resposta.Candidatos);
    }

    [Fact]
    public async Task Devolve_os_melhores_aprovados_ate_o_limite_pedido()
    {
        VeiculoComNota(10);
        var melhor = VeiculoComNota(90);
        var segundo = VeiculoComNota(50);
        VeiculoComNota(100, ativo: false);

        var resposta = await RecomendarAsync(top: 2);

        Assert.Equal([(melhor, 90m), (segundo, 50m)], resposta.Recomendacoes.Select(r => (r.VeiculoId, r.Nota)));
        Assert.Equal(3, resposta.Candidatos);
    }

    [Fact]
    public async Task Sem_candidatos_a_lista_vem_vazia_e_as_contagens_explicam_o_motivo()
    {
        _leitura.Veiculos.Add(Veiculo(tipo: TipoDeVeiculo.Graneleiro));

        var resposta = await RecomendarAsync();

        Assert.Empty(resposta.Recomendacoes);
        Assert.Equal(0, resposta.Candidatos);
        Assert.Contains(new VeiculosEliminados(MotivoDeEliminacao.TipoIncompativel, 1), resposta.Eliminados);
    }

    [Fact]
    public async Task Carga_encerrada_viola_regra_de_negocio()
    {
        _carga.Encerrar();

        await Assert.ThrowsAsync<RegraDeNegocioException>(() => RecomendarAsync());
    }

    [Fact]
    public async Task Carga_desconhecida_nao_e_encontrada()
    {
        _leitura.Cargas.Clear();

        await Assert.ThrowsAsync<RecursoNaoEncontradoException>(() => RecomendarAsync());
    }

    [Fact]
    public async Task Tudo_e_lido_no_mesmo_instante()
    {
        VeiculoComNota(50);

        await RecomendarAsync();

        Assert.Equal(1, _leitura.InstantesFixados);
        Assert.False(_leitura.LeuForaDoInstante);
    }

    private Guid VeiculoComNota(decimal nota, bool ativo = true)
    {
        var veiculo = Veiculo(ativo: ativo);
        _leitura.Veiculos.Add(veiculo);
        _notas[veiculo.Id] = nota;

        return veiculo.Id;
    }

    // As notas de teste são fixas: o cálculo de cada critério tem os seus próprios testes.
    private Task<RecomendarVeiculosResponse> RecomendarAsync(int top = 5)
    {
        var motor = new MotorDeRecomendacao(
            [new CriterioFixo("Fixo", veiculoId => _notas.GetValueOrDefault(veiculoId))],
            new Dictionary<string, decimal> { ["Fixo"] = 1 });

        return new RecomendarVeiculosHandler(_leitura, motor)
            .Handle(new RecomendarVeiculosQuery(_carga.Id, top), TestContext.Current.CancellationToken).AsTask();
    }
}
