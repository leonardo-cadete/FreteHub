using FreteHub.Cargas.Domain;
using FreteHub.Cargas.Features.PublicarCarga;
using FreteHub.Contracts.Comum.Erros;
using FreteHub.Contracts.Eventos.Cargas;

namespace FreteHub.Testes.Unidade.Cargas;

public class PublicarCargaHandlerTestes
{
    private static readonly DateTimeOffset Agora = CargaDeTeste.Agora;

    private static readonly PublicarCargaCommand Comando = new(Guid.NewGuid(), "chave-1", new PublicarCargaRequest(
        new LocalRequest("Sorriso", -12.54, -55.72),
        new LocalRequest("Santos", -23.96, -46.33),
        PesoKg: 12_000,
        VolumeM3: 40,
        TipoDeCarga.Granel,
        new JanelaDeColetaRequest(Agora.AddHours(1), Agora.AddHours(5))));

    [Fact]
    public async Task Publica_a_carga_e_anuncia_o_evento()
    {
        var cargas = new RepositorioDeCargasEmMemoria();

        var resultado = await PublicarAsync(cargas, Comando);

        Assert.False(resultado.Repetida);
        Assert.Equal(StatusDaCarga.Publicada, resultado.Carga.Status);
        var evento = Assert.IsType<CargaPublicada>(Assert.Single(cargas.Eventos));
        Assert.Equal(
            new RetratoDaCarga(resultado.Carga.Id, TipoDeCarga.Granel, 12_000, 40, -12.54, -55.72),
            evento.Carga);
    }

    [Fact]
    public async Task Repetir_devolve_a_mesma_carga_sem_novo_evento_mesmo_com_a_janela_ja_iniciada()
    {
        var cargas = new RepositorioDeCargasEmMemoria();
        var primeira = await PublicarAsync(cargas, Comando);

        var segunda = await PublicarAsync(cargas, Comando, Agora.AddHours(2));

        Assert.Equal(primeira with { Repetida = true }, segunda);
        Assert.Single(cargas.Eventos);
    }

    [Fact]
    public async Task Mesma_chave_com_outro_conteudo_e_conflito()
    {
        var cargas = new RepositorioDeCargasEmMemoria();
        await PublicarAsync(cargas, Comando);

        await Assert.ThrowsAsync<ConflitoException>(() =>
            PublicarAsync(cargas, Comando with { Dados = Comando.Dados with { PesoKg = 1 } }));
    }

    [Fact]
    public async Task A_chave_vale_por_embarcador()
    {
        var cargas = new RepositorioDeCargasEmMemoria();
        var primeira = await PublicarAsync(cargas, Comando);

        var outra = await PublicarAsync(cargas, Comando with { EmbarcadorId = Guid.NewGuid() });

        Assert.False(outra.Repetida);
        Assert.NotEqual(primeira.Carga.Id, outra.Carga.Id);
    }

    [Fact]
    public async Task Quem_perde_a_corrida_com_outro_conteudo_recebe_conflito()
    {
        var cargas = new RepositorioDeCargasEmMemoria { GravadaPorOutraRequisicao = CargaDeTeste.Publicar() };

        await Assert.ThrowsAsync<ConflitoException>(() => PublicarAsync(cargas, Comando));
    }

    [Fact]
    public async Task Janela_ja_iniciada_viola_regra_de_negocio()
    {
        await Assert.ThrowsAsync<RegraDeNegocioException>(() =>
            PublicarAsync(new RepositorioDeCargasEmMemoria(), Comando, Agora.AddHours(1)));
    }

    private static Task<PublicarCargaResult> PublicarAsync(
        RepositorioDeCargasEmMemoria cargas, PublicarCargaCommand comando, DateTimeOffset? quando = null) =>
        new PublicarCargaHandler(cargas, new RelogioParado(quando ?? Agora))
            .Handle(comando, TestContext.Current.CancellationToken).AsTask();
}
