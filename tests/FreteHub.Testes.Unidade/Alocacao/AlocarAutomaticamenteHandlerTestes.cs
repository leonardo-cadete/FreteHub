using FreteHub.Alocacao.Domain;
using FreteHub.Alocacao.Domain.Score;
using FreteHub.Alocacao.Features.AlocarAutomaticamente;
using FreteHub.Contracts.Comum.Erros;
using FreteHub.Contracts.Eventos.Alocacao;
using static FreteHub.Testes.Unidade.Alocacao.Exemplos;

namespace FreteHub.Testes.Unidade.Alocacao;

/// <summary>
/// A leitura guarda os veículos como estavam ao recomendar, e o repositório, como estão ao reservar.
/// A diferença entre os dois é o que outros pedidos fizeram nesse meio-tempo.
/// </summary>
public class AlocarAutomaticamenteHandlerTestes
{
    private readonly Carga _carga = Carga();
    private readonly Dictionary<Guid, decimal> _notas = [];
    private readonly LeituraParaRecomendacaoEmMemoria _leitura;
    private readonly RepositorioDeAlocacoesEmMemoria _repositorio;

    public AlocarAutomaticamenteHandlerTestes()
    {
        _leitura = new() { Cargas = [_carga] };
        _repositorio = new() { Cargas = [_carga] };
    }

    [Fact]
    public async Task Reserva_o_melhor_recomendado_explica_a_escolha_e_anuncia_a_alocacao()
    {
        VeiculoComNota(50);
        var melhor = VeiculoComNota(90);

        var resultado = await AlocarAsync();

        Assert.False(resultado.Repetida);
        Assert.Equal((melhor.Id, StatusDaAlocacao.Ativa), (resultado.Alocacao.VeiculoId, resultado.Alocacao.Status));
        Assert.Equal((90m, "Fixo explicado."), (resultado.Alocacao.Recomendacao!.Nota, resultado.Alocacao.Recomendacao.Justificativa));
        Assert.Equal(_carga.Medida, melhor.Reservado);
        Assert.Equal(new AlocacaoConfirmada(resultado.Alocacao.Id, _carga.Id, Numero: 1), Assert.Single(_repositorio.Eventos));
        Assert.True(_repositorio.UltimaTransacao!.Confirmada);
    }

    [Fact]
    public async Task Veiculo_que_encheu_ou_foi_inativado_desde_a_recomendacao_da_lugar_ao_seguinte()
    {
        var encheu = VeiculoComNota(90, aoReservar: Cheio);
        VeiculoComNota(80, aoReservar: id => Veiculo(id: id, ativo: false));
        var terceiro = VeiculoComNota(70);

        var resultado = await AlocarAsync();

        Assert.Equal(terceiro.Id, resultado.Alocacao.VeiculoId);
        Assert.Equal(encheu.Capacidade, encheu.Reservado);
        Assert.Equal(1, Assert.Single(_repositorio.Alocacoes).Numero);
    }

    [Fact]
    public async Task Depois_de_tres_recusas_desiste_sem_tentar_o_quarto()
    {
        VeiculoComNota(90, aoReservar: Cheio);
        VeiculoComNota(80, aoReservar: Cheio);
        VeiculoComNota(70, aoReservar: Cheio);
        var quarto = VeiculoComNota(60);

        await Assert.ThrowsAsync<ConflitoException>(AlocarAsync);

        Assert.Equal(Medida.Zero, quarto.Reservado);
        Assert.Empty(_repositorio.Eventos);
        Assert.False(_repositorio.UltimaTransacao!.Confirmada);
    }

    [Fact]
    public async Task Sem_nenhum_candidato_e_conflito()
    {
        await Assert.ThrowsAsync<ConflitoException>(AlocarAsync);

        Assert.Empty(_repositorio.Alocacoes);
    }

    [Fact]
    public async Task Carga_ja_alocada_devolve_a_mesma_alocacao_mesmo_sem_nenhum_candidato()
    {
        VeiculoComNota(90);
        var primeira = await AlocarAsync();
        _leitura.Veiculos.Clear();

        var segunda = await AlocarAsync();

        Assert.True(segunda.Repetida);
        Assert.Equal(primeira.Alocacao with { Recomendacao = null }, segunda.Alocacao);
        Assert.Single(_repositorio.Eventos);
    }

    [Fact]
    public async Task Carga_encerrada_viola_regra_de_negocio()
    {
        VeiculoComNota(90);
        _carga.Encerrar();

        await Assert.ThrowsAsync<RegraDeNegocioException>(AlocarAsync);
    }

    [Fact]
    public async Task Carga_desconhecida_nao_e_encontrada()
    {
        _leitura.Cargas.Clear();

        await Assert.ThrowsAsync<RecursoNaoEncontradoException>(AlocarAsync);
    }

    private static Veiculo Cheio(Guid id)
    {
        var veiculo = Veiculo(id: id);
        veiculo.Reservar(Carga(pesoKg: veiculo.Capacidade.PesoKg, volumeM3: veiculo.Capacidade.VolumeM3));

        return veiculo;
    }

    /// <summary>Veículo livre ao recomendar. Ao reservar, continua igual ou é o que <paramref name="aoReservar"/> disser.</summary>
    /// <returns>O veículo como está ao reservar.</returns>
    private Veiculo VeiculoComNota(decimal nota, Func<Guid, Veiculo>? aoReservar = null)
    {
        var recomendado = Veiculo();
        var atual = aoReservar?.Invoke(recomendado.Id) ?? recomendado;

        _notas[recomendado.Id] = nota;
        _leitura.Veiculos.Add(recomendado);
        _repositorio.Veiculos.Add(atual);

        return atual;
    }

    private Task<AlocarAutomaticamenteResult> AlocarAsync()
    {
        var motor = new MotorDeRecomendacao(
            [new CriterioFixo("Fixo", veiculoId => _notas[veiculoId])],
            new Dictionary<string, decimal> { ["Fixo"] = 1 });

        return new AlocarAutomaticamenteHandler(_leitura, motor, _repositorio, new RelogioParado(Agora))
            .Handle(new AlocarAutomaticamenteCommand(_carga.Id), TestContext.Current.CancellationToken).AsTask();
    }
}
