using FreteHub.Alocacao.Domain;
using FreteHub.Alocacao.Features.AlocarCarga;
using FreteHub.Contracts.Comum.Erros;
using FreteHub.Contracts.Eventos.Alocacao;
using static FreteHub.Testes.Unidade.Alocacao.Exemplos;

namespace FreteHub.Testes.Unidade.Alocacao;

public class AlocarCargaHandlerTestes
{
    private readonly Carga _carga = Carga(pesoKg: 10_000, volumeM3: 50);
    private readonly Veiculo _veiculo = Veiculo(pesoKg: 10_000, volumeM3: 50);
    private readonly RepositorioDeAlocacoesEmMemoria _repositorio;

    public AlocarCargaHandlerTestes() => _repositorio = new() { Cargas = [_carga], Veiculos = [_veiculo] };

    [Fact]
    public async Task Reserva_a_capacidade_e_anuncia_a_alocacao()
    {
        var resultado = await AlocarAsync(_carga.Id, _veiculo.Id);

        Assert.False(resultado.Repetida);
        Assert.Equal(StatusDaAlocacao.Ativa, resultado.Alocacao.Status);
        Assert.Equal(_carga.Medida, _veiculo.Reservado);
        Assert.Equal(new AlocacaoConfirmada(resultado.Alocacao.Id, _carga.Id, Numero: 1), Assert.Single(_repositorio.Eventos));
        Assert.True(_repositorio.UltimaTransacao!.Confirmada);
    }

    [Fact]
    public async Task Repetir_devolve_a_mesma_alocacao_mesmo_com_o_veiculo_ja_cheio()
    {
        var primeira = await AlocarAsync(_carga.Id, _veiculo.Id);

        var segunda = await AlocarAsync(_carga.Id, _veiculo.Id);

        Assert.Equal(primeira with { Repetida = true }, segunda);
        Assert.Equal(_carga.Medida, _veiculo.Reservado);
        Assert.Single(_repositorio.Eventos);
    }

    [Fact]
    public async Task Carga_ja_alocada_a_outro_veiculo_e_conflito()
    {
        var outro = Veiculo();
        _repositorio.Veiculos.Add(outro);
        await AlocarAsync(_carga.Id, _veiculo.Id);

        await Assert.ThrowsAsync<ConflitoException>(() => AlocarAsync(_carga.Id, outro.Id));

        Assert.Equal(Medida.Zero, outro.Reservado);
        Assert.False(_repositorio.UltimaTransacao!.Confirmada);
    }

    [Fact]
    public async Task Carga_ou_veiculo_desconhecido_nao_e_encontrado()
    {
        await Assert.ThrowsAsync<RecursoNaoEncontradoException>(() => AlocarAsync(Guid.NewGuid(), _veiculo.Id));
        await Assert.ThrowsAsync<RecursoNaoEncontradoException>(() => AlocarAsync(_carga.Id, Guid.NewGuid()));
    }

    private Task<AlocarCargaResult> AlocarAsync(Guid cargaId, Guid veiculoId) =>
        new AlocarCargaHandler(_repositorio, new RelogioParado(Agora))
            .Handle(new AlocarCargaCommand(cargaId, veiculoId), TestContext.Current.CancellationToken).AsTask();
}
