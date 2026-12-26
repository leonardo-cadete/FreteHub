using System.Net;
using System.Text.Json;
using FreteHub.Testes.Integracao.Infra;

namespace FreteHub.Testes.Integracao.Frota;

public class ListarVeiculosTestes(FreteHubApi api)
{
    private const string Transportadora1 = "a0000000-0000-0000-0000-000000000001";
    private const string Transportadora2 = "a0000000-0000-0000-0000-000000000002";

    [Fact]
    public async Task Paginas_nao_repetem_nem_pulam_veiculos()
    {
        var transportadora = await api.EntrarComoAsync("transportadora2");
        await CadastrarAsync(transportadora, quantidade: 5, tipo: "Graneleiro");

        var tudo = await ListarAsync(transportadora, "tipo=Graneleiro&tamanhoPagina=100");
        var total = tudo.GetProperty("totalDeItens").GetInt32();
        var emPaginas = new List<string>();
        for (var pagina = 1; emPaginas.Count < total; pagina++)
        {
            emPaginas.AddRange(Placas(await ListarAsync(transportadora, $"tipo=Graneleiro&tamanhoPagina=2&pagina={pagina}")));
        }

        Assert.True(total >= 5);
        Assert.Equal(Placas(tudo), emPaginas);
    }

    [Fact]
    public async Task Transportadora_so_lista_os_proprios_veiculos_mesmo_filtrando_por_outra()
    {
        var transportadora1 = await api.EntrarComoAsync("transportadora1");
        var transportadora2 = await api.EntrarComoAsync("transportadora2");
        await CadastrarAsync(transportadora1, quantidade: 1, tipo: "Bau");
        await CadastrarAsync(transportadora2, quantidade: 1, tipo: "Bau");

        var proprios = await ListarAsync(transportadora1, "tamanhoPagina=100");
        var alheios = await ListarAsync(transportadora1, $"transportadoraId={Transportadora2}");
        var doOperador = await ListarAsync(await api.EntrarComoAsync("operador"), $"transportadoraId={Transportadora2}");

        Assert.All(Itens(proprios), veiculo => Assert.Equal(Transportadora1, veiculo.GetProperty("transportadoraId").GetString()));
        Assert.Equal(0, alheios.GetProperty("totalDeItens").GetInt32());
        Assert.NotEmpty(Itens(doOperador));
    }

    [Fact]
    public async Task Tamanho_padrao_da_pagina_e_20()
    {
        var pagina = await ListarAsync(await api.EntrarComoAsync("operador"), "status=Ativo");

        Assert.Equal(20, pagina.GetProperty("tamanhoPagina").GetInt32());
    }

    [Theory]
    [InlineData("tamanhoPagina=101", "tamanhoPagina")]
    [InlineData("tamanhoPagina=0", "tamanhoPagina")]
    [InlineData("pagina=0", "pagina")]
    [InlineData("pagina=2147483647", "pagina")]
    [InlineData("tipo=99", "tipo")]
    public async Task Filtro_invalido_devolve_400_apontando_o_campo(string filtro, string campo)
    {
        var operador = await api.EntrarComoAsync("operador");

        var problema = await operador.BuscarAsync($"/frota/veiculos?{filtro}").LerAsync(HttpStatusCode.BadRequest);

        Assert.True(problema.GetProperty("errors").TryGetProperty(campo, out _), problema.ToString());
    }

    [Fact]
    public async Task Status_desconhecido_devolve_400_citando_o_parametro()
    {
        var operador = await api.EntrarComoAsync("operador");

        var problema = await operador.BuscarAsync("/frota/veiculos?status=Quebrado").LerAsync(HttpStatusCode.BadRequest);

        Assert.Equal("O valor \"Quebrado\" não é aceito em status.", problema.GetProperty("detail").GetString());
    }

    private static async Task CadastrarAsync(HttpClient transportadora, int quantidade, string tipo)
    {
        for (var i = 0; i < quantidade; i++)
        {
            await new VeiculoDeTeste { Tipo = tipo }.CadastrarAsync(transportadora);
        }
    }

    private static Task<JsonElement> ListarAsync(HttpClient cliente, string filtro) =>
        cliente.BuscarAsync($"/frota/veiculos?{filtro}").LerAsync(HttpStatusCode.OK);

    private static IEnumerable<JsonElement> Itens(JsonElement pagina) => pagina.GetProperty("itens").EnumerateArray();

    private static IEnumerable<string> Placas(JsonElement pagina) =>
        Itens(pagina).Select(veiculo => veiculo.GetProperty("placa").GetString()!);
}
