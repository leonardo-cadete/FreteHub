using System.Net;
using FreteHub.Testes.Integracao.Infra;

namespace FreteHub.Testes.Integracao.Cargas;

public class PublicarCargaTestes(FreteHubApi api)
{
    private static readonly DateTimeOffset Amanha = DateTimeOffset.UtcNow.AddDays(1);

    [Fact]
    public async Task Repetir_a_chamada_devolve_200_com_a_mesma_carga()
    {
        var embarcador = await api.EntrarComoAsync("embarcador1");
        var carga = new CargaDeTeste();
        var chave = Guid.NewGuid().ToString();

        var primeira = await carga.EnviarAsync(embarcador, chave).LerAsync(HttpStatusCode.Created);
        var segunda = await carga.EnviarAsync(embarcador, chave).LerAsync(HttpStatusCode.OK);

        Assert.Equal("Publicada", primeira.GetProperty("status").GetString());
        Assert.Equal(primeira.ToString(), segunda.ToString());
    }

    [Fact]
    public async Task Mesma_chave_com_outro_conteudo_devolve_409()
    {
        var embarcador = await api.EntrarComoAsync("embarcador1");
        var carga = new CargaDeTeste();
        var chave = Guid.NewGuid().ToString();
        await carga.EnviarAsync(embarcador, chave).LerAsync(HttpStatusCode.Created);

        await (carga with { PesoKg = 2 }).EnviarAsync(embarcador, chave).LerAsync(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Chamadas_iguais_e_simultaneas_criam_uma_so_carga()
    {
        var embarcador = await api.EntrarComoAsync("embarcador1");
        var carga = new CargaDeTeste();
        var chave = Guid.NewGuid().ToString();

        var respostas = await Task.WhenAll(Enumerable.Range(0, 20).Select(_ => carga.EnviarAsync(embarcador, chave)));

        Assert.Single(respostas, resposta => resposta.StatusCode == HttpStatusCode.Created);
        Assert.Equal(19, respostas.Count(resposta => resposta.StatusCode == HttpStatusCode.OK));
        var ids = await Task.WhenAll(respostas.Select(async resposta =>
            (await resposta.LerAsync(resposta.StatusCode)).GetProperty("id").GetGuid()));
        var id = Assert.Single(ids.Distinct());
        Assert.Equal(["CargaPublicada"], await api.EventosDaCargaAsync(id));
    }

    [Fact]
    public async Task Chave_ausente_ou_longa_demais_devolve_400_citando_o_cabecalho()
    {
        var embarcador = await api.EntrarComoAsync("embarcador1");

        var ausente = await new CargaDeTeste().EnviarAsync(embarcador, chave: null).LerAsync(HttpStatusCode.BadRequest);
        var longa = await new CargaDeTeste().EnviarAsync(embarcador, new string('x', 201)).LerAsync(HttpStatusCode.BadRequest);

        Assert.Equal("Informe o cabeçalho Idempotency-Key.", ausente.GetProperty("detail").GetString());
        Assert.True(longa.GetProperty("errors").TryGetProperty("idempotencyKey", out _), longa.ToString());
    }

    [Fact]
    public async Task Janela_no_passado_devolve_422()
    {
        var carga = new CargaDeTeste { JanelaDeColeta = new(DateTimeOffset.UtcNow.AddMinutes(-1), Amanha) };

        await carga.EnviarAsync(await api.EntrarComoAsync("embarcador1"), "janela-no-passado")
            .LerAsync(HttpStatusCode.UnprocessableEntity);
    }

    public static TheoryData<string, CargaDeTeste> EntradasInvalidas => new()
    {
        { "origem", new() { Origem = null } },
        { "origem.cidade", new() { Origem = new("", 0, 0) } },
        { "origem.cidade", new() { Origem = new("Nulo\0", 0, 0) } },
        { "origem.latitude", new() { Origem = new("Sorriso", 91, 0) } },
        { "origem.longitude", new() { Origem = new("Sorriso", 0, null) } },
        { "destino", new() { Destino = null } },
        { "destino", new() { Destino = new("Outro nome", -12.54, -55.72) } },
        { "pesoKg", new() { PesoKg = 0 } },
        { "volumeM3", new() { VolumeM3 = 0.0001m } },
        { "janelaDeColeta", new() { JanelaDeColeta = null } },
        { "janelaDeColeta.inicio", new() { JanelaDeColeta = new(null, Amanha) } },
        { "janelaDeColeta.fim", new() { JanelaDeColeta = new(Amanha, null) } },
        { "janelaDeColeta.fim", new() { JanelaDeColeta = new(Amanha, Amanha) } }
    };

    [Theory]
    [MemberData(nameof(EntradasInvalidas), DisableDiscoveryEnumeration = true)]
    public async Task Entrada_invalida_devolve_400_apontando_o_campo(string campo, CargaDeTeste carga)
    {
        var embarcador = await api.EntrarComoAsync("embarcador1");

        var problema = await carga.EnviarAsync(embarcador, Guid.NewGuid().ToString()).LerAsync(HttpStatusCode.BadRequest);

        Assert.True(problema.GetProperty("errors").TryGetProperty(campo, out _), problema.ToString());
    }

    [Theory]
    [InlineData("transportadora1")]
    [InlineData("operador")]
    public async Task So_o_embarcador_publica(string login)
    {
        await new CargaDeTeste().EnviarAsync(await api.EntrarComoAsync(login), "sem-permissao").LerAsync(HttpStatusCode.Forbidden);
    }
}
