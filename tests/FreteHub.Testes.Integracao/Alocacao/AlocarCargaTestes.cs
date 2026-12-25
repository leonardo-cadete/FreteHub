using System.Net;
using FreteHub.Contracts.Eventos.Frota;
using FreteHub.Testes.Integracao.Infra;

namespace FreteHub.Testes.Integracao.Alocacao;

public class AlocarCargaTestes(FreteHubApi api)
{
    [Fact]
    public async Task Veiculo_inativo_ou_incompativel_devolve_422_e_nao_reserva()
    {
        var operador = await api.EntrarComoAsync("operador");
        var cargaId = await api.CriarCargaAsync();
        var inativo = await api.CriarVeiculoAsync(ativo: false);
        var incompativel = await api.CriarVeiculoAsync(tipo: TipoDeVeiculo.Graneleiro);

        await operador.PostarAsync("/alocacoes", new { cargaId, veiculoId = inativo }).LerAsync(HttpStatusCode.UnprocessableEntity);
        await operador.PostarAsync("/alocacoes", new { cargaId, veiculoId = incompativel }).LerAsync(HttpStatusCode.UnprocessableEntity);

        Assert.Equal(0, await api.AlocacoesAtivasAsync(inativo) + await api.AlocacoesAtivasAsync(incompativel));
    }

    [Fact]
    public async Task Carga_ou_veiculo_desconhecido_devolve_404()
    {
        var operador = await api.EntrarComoAsync("operador");
        var cargaId = await api.CriarCargaAsync();
        var veiculoId = await api.CriarVeiculoAsync();

        await operador.PostarAsync("/alocacoes", new { cargaId, veiculoId = Guid.NewGuid() }).LerAsync(HttpStatusCode.NotFound);
        await operador.PostarAsync("/alocacoes", new { cargaId = Guid.NewGuid(), veiculoId }).LerAsync(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Alocacao_desconhecida_devolve_404()
    {
        var operador = await api.EntrarComoAsync("operador");

        await operador.BuscarAsync($"/alocacoes/{Guid.NewGuid()}").LerAsync(HttpStatusCode.NotFound);
        await operador.PostarAsync($"/alocacoes/{Guid.NewGuid()}/cancelar").LerAsync(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Campo_ausente_devolve_400_apontando_o_campo()
    {
        var problema = await (await api.EntrarComoAsync("operador"))
            .PostarAsync("/alocacoes", new { cargaId = Guid.NewGuid() })
            .LerAsync(HttpStatusCode.BadRequest);

        Assert.True(problema.GetProperty("errors").TryGetProperty("veiculoId", out _), problema.ToString());
    }

    [Theory]
    [InlineData("transportadora1")]
    [InlineData("embarcador1")]
    public async Task So_o_operador_mexe_em_alocacoes(string login)
    {
        var usuario = await api.EntrarComoAsync(login);

        await usuario.PostarAsync("/alocacoes", new { cargaId = Guid.NewGuid(), veiculoId = Guid.NewGuid() }).LerAsync(HttpStatusCode.Forbidden);
        await usuario.PostarAsync($"/alocacoes/{Guid.NewGuid()}/cancelar").LerAsync(HttpStatusCode.Forbidden);
        await usuario.BuscarAsync($"/alocacoes/{Guid.NewGuid()}").LerAsync(HttpStatusCode.Forbidden);
    }
}
