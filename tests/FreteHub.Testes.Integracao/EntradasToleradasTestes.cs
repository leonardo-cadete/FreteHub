using System.Net;
using System.Net.Http.Headers;
using FreteHub.Testes.Integracao.Cargas;
using FreteHub.Testes.Integracao.Frota;
using FreteHub.Testes.Integracao.Infra;

namespace FreteHub.Testes.Integracao;

/// <summary>O que clientes de verdade mandam: cabeçalhos genéricos, filtros vazios e listas onde só cabe um valor.</summary>
public class EntradasToleradasTestes(FreteHubApi api)
{
    [Theory]
    [InlineData("text/html")]
    [InlineData("text/plain")]
    public async Task Erro_e_problem_details_mesmo_para_quem_nao_pede_json(string formato)
    {
        var operador = await api.EntrarComoAsync("operador");
        var anonimo = api.CreateClient();
        operador.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(formato));
        anonimo.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(formato));

        var inexistente = await operador.BuscarAsync($"/cargas/{Guid.NewGuid()}");
        var semToken = await anonimo.BuscarAsync("/cargas");

        Assert.Equal((HttpStatusCode.NotFound, "application/problem+json"), (inexistente.StatusCode, inexistente.Content.Headers.ContentType?.MediaType));
        Assert.Equal((HttpStatusCode.Unauthorized, "application/problem+json"), (semToken.StatusCode, semToken.Content.Headers.ContentType?.MediaType));
    }

    [Theory]
    [InlineData("/frota/veiculos?transportadoraId=&tipo=&status=&pagina=&tamanhoPagina=")]
    [InlineData("/cargas?embarcadorId=&status=&de=&ate=&pagina=&tamanhoPagina=")]
    public async Task Filtro_vazio_vale_como_ausente(string rota)
    {
        var pagina = await (await api.EntrarComoAsync("operador")).BuscarAsync(rota).LerAsync(HttpStatusCode.OK);

        Assert.Equal(20, pagina.GetProperty("tamanhoPagina").GetInt32());
    }

    [Fact]
    public async Task Filtro_vazio_nao_anula_os_demais()
    {
        var pagina = await (await api.EntrarComoAsync("operador"))
            .BuscarAsync("/frota/veiculos?tipo=&tamanhoPagina=7").LerAsync(HttpStatusCode.OK);

        Assert.Equal(7, pagina.GetProperty("tamanhoPagina").GetInt32());
    }

    [Fact]
    public async Task Lista_de_tipos_nao_vira_um_terceiro_tipo()
    {
        var embarcador = await api.EntrarComoAsync("embarcador1");
        var transportadora = await api.EntrarComoAsync("transportadora1");

        await new CargaDeTeste { Tipo = "Seca, Granel" }.EnviarAsync(embarcador, chave: Guid.NewGuid().ToString()).LerAsync(HttpStatusCode.BadRequest);
        await transportadora.PostarAsync("/frota/veiculos", new VeiculoDeTeste { Tipo = "Bau, Sider" }).LerAsync(HttpStatusCode.BadRequest);
        await transportadora.BuscarAsync("/frota/veiculos?tipo=Bau,Sider").LerAsync(HttpStatusCode.BadRequest);
        await embarcador.BuscarAsync("/cargas?status=Publicada,Alocada").LerAsync(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Corpo_ausente_e_explicado_sem_termos_internos()
    {
        var transportadora = await api.EntrarComoAsync("transportadora1");

        var problema = await transportadora.PostAsync("/frota/veiculos", null, TestContext.Current.CancellationToken)
            .LerAsync(HttpStatusCode.BadRequest);

        Assert.Equal("O corpo da requisição é obrigatório.", problema.GetProperty("detail").GetString());
    }
}
