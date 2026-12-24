using System.Net;
using System.Text.Json;
using FreteHub.Testes.Integracao.Infra;

namespace FreteHub.Testes.Integracao.Cargas;

public class ListarCargasTestes(FreteHubApi api)
{
    private const string Embarcador1 = "e0000000-0000-0000-0000-000000000001";
    private const string Embarcador2 = "e0000000-0000-0000-0000-000000000002";

    [Fact]
    public async Task Paginas_vem_das_mais_recentes_para_as_mais_antigas_sem_repetir_nem_pular()
    {
        var embarcador = await api.EntrarComoAsync("embarcador2");
        var publicadas = await PublicarAsync(embarcador, quantidade: 5);
        var criacao = await Task.WhenAll(publicadas.Select(id => CriadaEmAsync(embarcador, id)));
        var periodo = $"de={Uri.EscapeDataString(criacao.First())}&ate={Uri.EscapeDataString(criacao.Last())}";

        var emPaginas = new List<Guid>();
        for (var pagina = 1; pagina <= 3; pagina++)
        {
            var lida = await ListarAsync(embarcador, $"{periodo}&tamanhoPagina=2&pagina={pagina}");
            Assert.Equal(5, lida.GetProperty("totalDeItens").GetInt32());
            emPaginas.AddRange(Ids(lida));
        }

        Assert.Equal(publicadas.Reverse(), emPaginas);
    }

    [Fact]
    public async Task Embarcador_so_lista_as_proprias_cargas_mesmo_filtrando_por_outro()
    {
        var embarcador1 = await api.EntrarComoAsync("embarcador1");
        var alheia = Assert.Single(await PublicarAsync(await api.EntrarComoAsync("embarcador2"), quantidade: 1));
        await PublicarAsync(embarcador1, quantidade: 1);

        var proprias = await ListarAsync(embarcador1, "tamanhoPagina=100");
        var alheias = await ListarAsync(embarcador1, $"embarcadorId={Embarcador2}");
        var doOperador = await ListarAsync(await api.EntrarComoAsync("operador"), $"embarcadorId={Embarcador2}&tamanhoPagina=100");

        Assert.All(Itens(proprias), carga => Assert.Equal(Embarcador1, carga.GetProperty("embarcadorId").GetString()));
        Assert.Equal(0, alheias.GetProperty("totalDeItens").GetInt32());
        Assert.Contains(alheia, Ids(doOperador));
    }

    [Fact]
    public async Task Filtra_por_status()
    {
        var embarcador = await api.EntrarComoAsync("embarcador1");
        var ids = await PublicarAsync(embarcador, quantidade: 2);
        await embarcador.PostarAsync($"/cargas/{ids[0]}/cancelar").LerAsync(HttpStatusCode.OK);

        var canceladas = await ListarAsync(embarcador, "status=Cancelada&tamanhoPagina=100");

        Assert.Contains(ids[0], Ids(canceladas));
        Assert.DoesNotContain(ids[1], Ids(canceladas));
    }

    [Fact]
    public async Task Periodo_sem_fuso_vale_como_utc()
    {
        var embarcador = await api.EntrarComoAsync("embarcador1");
        var id = Assert.Single(await PublicarAsync(embarcador, quantidade: 1));
        var agora = DateTimeOffset.UtcNow;

        var recentes = await ListarAsync(embarcador, $"de={agora.AddMinutes(-30):yyyy-MM-ddTHH:mm:ss}&tamanhoPagina=100");
        var futuras = await ListarAsync(embarcador, $"de={agora.AddMinutes(30):yyyy-MM-ddTHH:mm:ss}");

        Assert.Contains(id, Ids(recentes));
        Assert.Equal(0, futuras.GetProperty("totalDeItens").GetInt32());
    }

    [Theory]
    [InlineData("tamanhoPagina=101", "tamanhoPagina")]
    [InlineData("pagina=0", "pagina")]
    [InlineData("status=99", "status")]
    [InlineData("de=2027-01-02T00:00:00Z&ate=2027-01-01T00:00:00Z", "ate")]
    public async Task Filtro_invalido_devolve_400_apontando_o_campo(string filtro, string campo)
    {
        var operador = await api.EntrarComoAsync("operador");

        var problema = await operador.BuscarAsync($"/cargas?{filtro}").LerAsync(HttpStatusCode.BadRequest);

        Assert.True(problema.GetProperty("errors").TryGetProperty(campo, out _), problema.ToString());
    }

    private static async Task<Guid[]> PublicarAsync(HttpClient embarcador, int quantidade)
    {
        var ids = new Guid[quantidade];
        for (var i = 0; i < quantidade; i++)
        {
            ids[i] = await new CargaDeTeste().PublicarAsync(embarcador);
        }

        return ids;
    }

    private static async Task<string> CriadaEmAsync(HttpClient embarcador, Guid id) =>
        (await embarcador.BuscarAsync($"/cargas/{id}").LerAsync(HttpStatusCode.OK)).GetProperty("criadaEm").GetString()!;

    private static Task<JsonElement> ListarAsync(HttpClient cliente, string filtro) =>
        cliente.BuscarAsync($"/cargas?{filtro}").LerAsync(HttpStatusCode.OK);

    private static IEnumerable<JsonElement> Itens(JsonElement pagina) => pagina.GetProperty("itens").EnumerateArray();

    private static IEnumerable<Guid> Ids(JsonElement pagina) => Itens(pagina).Select(carga => carga.GetProperty("id").GetGuid());
}
