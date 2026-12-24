using System.Net;
using FreteHub.Frota.Infra;
using FreteHub.Testes.Integracao.Infra;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FreteHub.Testes.Integracao.Frota;

public class CadastrarVeiculoTestes(FreteHubApi api)
{
    [Fact]
    public async Task Veiculo_cadastrado_nasce_ativo_e_pertence_a_transportadora_do_token()
    {
        var transportadora = await api.EntrarComoAsync("transportadora1");

        var id = await new VeiculoDeTeste().CadastrarAsync(transportadora);

        var veiculo = await transportadora.BuscarAsync($"/frota/veiculos/{id}").LerAsync(HttpStatusCode.OK);
        Assert.Equal("Ativo", veiculo.GetProperty("status").GetString());
        Assert.Equal("a0000000-0000-0000-0000-000000000001", veiculo.GetProperty("transportadoraId").GetString());
    }

    [Fact]
    public async Task Cadastro_grava_o_evento_no_outbox()
    {
        var transportadora = await api.EntrarComoAsync("transportadora1");

        var id = await new VeiculoDeTeste().CadastrarAsync(transportadora);

        await using var escopo = api.Services.CreateAsyncScope();
        var eventos = await escopo.ServiceProvider.GetRequiredService<FrotaDbContext>().Outbox
            .Where(mensagem => EF.Functions.JsonContains(mensagem.Conteudo, $$$"""{"Veiculo":{"VeiculoId":"{{{id}}}","Versao":1}}"""))
            .Select(mensagem => mensagem.Tipo)
            .ToListAsync(TestContext.Current.CancellationToken);
        Assert.Equal(["VeiculoCadastrado"], eventos);
    }

    [Fact]
    public async Task Placa_repetida_devolve_422_mesmo_em_minusculas()
    {
        var transportadora = await api.EntrarComoAsync("transportadora1");
        var original = new VeiculoDeTeste();
        await original.CadastrarAsync(transportadora);

        var repetida = original with { Placa = original.Placa.ToLowerInvariant() };

        await transportadora.PostarAsync("/frota/veiculos", repetida).LerAsync(HttpStatusCode.UnprocessableEntity);
    }

    public static TheoryData<string, VeiculoDeTeste> EntradasInvalidas => new()
    {
        { "placa", new() { Placa = "ABC1234" } },
        { "capacidadePesoKg", new() { CapacidadePesoKg = 0 } },
        { "capacidadePesoKg", new() { CapacidadePesoKg = 9_999_999_999 } },
        { "capacidadeVolumeM3", new() { CapacidadeVolumeM3 = -1 } },
        { "latitude", new() { Latitude = null } },
        { "latitude", new() { Latitude = 90.1 } },
        { "longitude", new() { Longitude = -180.1 } }
    };

    [Theory]
    [MemberData(nameof(EntradasInvalidas), DisableDiscoveryEnumeration = true)]
    public async Task Entrada_invalida_devolve_400_apontando_o_campo(string campo, VeiculoDeTeste veiculo)
    {
        var transportadora = await api.EntrarComoAsync("transportadora1");

        var problema = await transportadora.PostarAsync("/frota/veiculos", veiculo).LerAsync(HttpStatusCode.BadRequest);

        Assert.True(problema.GetProperty("errors").TryGetProperty(campo, out _), problema.ToString());
    }

    [Fact]
    public async Task Tipo_ausente_ou_desconhecido_devolve_400()
    {
        var transportadora = await api.EntrarComoAsync("transportadora1");
        var semTipo = new { placa = Placas.Nova(), capacidadePesoKg = 1, capacidadeVolumeM3 = 1, latitude = 0, longitude = 0 };

        var ausente = await transportadora.PostarAsync("/frota/veiculos", semTipo).LerAsync(HttpStatusCode.BadRequest);
        var desconhecido = await transportadora.PostarAsync("/frota/veiculos", new VeiculoDeTeste { Tipo = "Bicicleta" })
            .LerAsync(HttpStatusCode.BadRequest);

        Assert.True(ausente.GetProperty("errors").TryGetProperty("tipo", out _));
        Assert.Contains("$.tipo", desconhecido.GetProperty("detail").GetString());
    }
}
