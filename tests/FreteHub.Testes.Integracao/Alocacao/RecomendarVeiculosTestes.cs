using System.Net;
using FreteHub.Alocacao;
using FreteHub.Alocacao.Domain;
using FreteHub.Alocacao.Domain.Score;
using FreteHub.Alocacao.Features.RecomendarVeiculos;
using FreteHub.Alocacao.Infra;
using FreteHub.Contracts.Eventos.Cargas;
using FreteHub.Contracts.Eventos.Frota;
using FreteHub.Testes.Integracao.Infra;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace FreteHub.Testes.Integracao.Alocacao;

public class RecomendarVeiculosTestes(FreteHubApi api)
{
    [Fact]
    public async Task Filtra_no_banco_conta_os_eliminados_e_ordena_pela_nota()
    {
        await using var instancia = await api.CriarBancoIsoladoAsync("recomendacao", servicos => servicos.AddAlocacao());
        await using var escopo = instancia.CreateAsyncScope();
        var contexto = escopo.ServiceProvider.GetRequiredService<AlocacaoDbContext>();
        await contexto.Database.MigrateAsync(TestContext.Current.CancellationToken);

        var carga = Carga.De(new RetratoDaCarga(Guid.NewGuid(), TipoDeCarga.Seca, 5_000, 25, -12.54, -55.72));
        var perto = Veiculo(TipoDeVeiculo.Sider);
        var longe = Veiculo(TipoDeVeiculo.Bau, latitude: -14.54);
        var quaseCheio = Veiculo(TipoDeVeiculo.Refrigerado);
        quaseCheio.Reservar(carga);
        var semPeso = Veiculo(TipoDeVeiculo.Sider, pesoKg: 4_999);
        var semVolume = Veiculo(TipoDeVeiculo.Sider, volumeM3: 24);
        var incompativel = Veiculo(TipoDeVeiculo.Graneleiro, pesoKg: 1);
        Veiculo[] inativos = [Veiculo(TipoDeVeiculo.Sider, ativo: false), Veiculo(TipoDeVeiculo.Graneleiro, ativo: false)];
        contexto.AddRange([carga, perto, longe, quaseCheio, semPeso, semVolume, incompativel, .. inativos]);
        await contexto.SaveChangesAsync(TestContext.Current.CancellationToken);

        var resposta = await new RecomendarVeiculosHandler(
                escopo.ServiceProvider.GetRequiredService<ILeituraParaRecomendacao>(),
                instancia.GetRequiredService<MotorDeRecomendacao>())
            .Handle(new RecomendarVeiculosQuery(carga.Id, Top: 2), TestContext.Current.CancellationToken);

        Assert.Equal(8, resposta.VeiculosAnalisados);
        Assert.Equal(
            [new(MotivoDeEliminacao.Inativo, 2), new(MotivoDeEliminacao.TipoIncompativel, 1), new(MotivoDeEliminacao.SemCapacidade, 2)],
            resposta.Eliminados);
        Assert.Equal(3, resposta.Candidatos);

        // O que já tem carga fica cheio: 100 em tudo. O vazio do lado: 100 x 40% + 50 x 35% + 100 x 25%.
        Assert.Equal([(quaseCheio.Id, 100m), (perto.Id, 82.5m)], resposta.Recomendacoes.Select(r => (r.VeiculoId, r.Nota)));
    }

    [Fact]
    public async Task Resposta_da_api_traz_notas_justificativa_e_contagens_que_fecham()
    {
        var operador = await api.EntrarComoAsync("operador");
        var carga = await api.CriarCargaAsync();
        await api.CriarVeiculoAsync();

        var resposta = await operador.BuscarAsync($"/alocacoes/recomendacoes?cargaId={carga}&top=1").LerAsync(HttpStatusCode.OK);

        var eliminados = resposta.GetProperty("eliminados").EnumerateArray().ToArray();
        Assert.Equal(["Inativo", "TipoIncompativel", "SemCapacidade"], eliminados.Select(e => e.GetProperty("filtro").GetString()));
        Assert.Equal(
            resposta.GetProperty("veiculosAnalisados").GetInt32(),
            eliminados.Sum(e => e.GetProperty("quantidade").GetInt32()) + resposta.GetProperty("candidatos").GetInt32());

        var melhor = Assert.Single(resposta.GetProperty("recomendacoes").EnumerateArray());
        Assert.InRange(melhor.GetProperty("nota").GetDecimal(), 0, 100);
        Assert.NotEmpty(melhor.GetProperty("justificativa").GetString()!);
        Assert.Equal(
            [("Proximidade", 40), ("Aproveitamento", 35), ("Equilibrio", 25)],
            melhor.GetProperty("criterios").EnumerateArray()
                .Select(c => (c.GetProperty("criterio").GetString()!, c.GetProperty("peso").GetInt32())));
    }

    [Fact]
    public async Task Carga_encerrada_devolve_422_e_desconhecida_404()
    {
        var operador = await api.EntrarComoAsync("operador");
        var retrato = new RetratoDaCarga(Guid.NewGuid(), TipoDeCarga.Seca, 1_000, 5, -12.54, -55.72);
        await api.EntregarAsync(new CargaCancelada(retrato));

        await operador.BuscarAsync($"/alocacoes/recomendacoes?cargaId={retrato.CargaId}").LerAsync(HttpStatusCode.UnprocessableEntity);
        await operador.BuscarAsync($"/alocacoes/recomendacoes?cargaId={Guid.NewGuid()}").LerAsync(HttpStatusCode.NotFound);
    }

    [Theory]
    [InlineData("top=5")]
    [InlineData("cargaId=00000000-0000-0000-0000-000000000000")]
    [InlineData("cargaId=0f8fad5b-d9cb-469f-a165-70867728950e&top=0")]
    [InlineData("cargaId=0f8fad5b-d9cb-469f-a165-70867728950e&top=51")]
    public async Task Parametro_ausente_ou_fora_do_limite_devolve_400(string parametros) =>
        await (await api.EntrarComoAsync("operador")).BuscarAsync($"/alocacoes/recomendacoes?{parametros}").LerAsync(HttpStatusCode.BadRequest);

    [Fact]
    public async Task So_o_operador_pede_recomendacoes() =>
        await (await api.EntrarComoAsync("embarcador1"))
            .BuscarAsync($"/alocacoes/recomendacoes?cargaId={Guid.NewGuid()}").LerAsync(HttpStatusCode.Forbidden);

    [Theory]
    [InlineData("Proximidade", "-1", "Recomendacao:Pesos:Proximidade não pode ser negativo.")]
    [InlineData("Proximidad", "40", "Recomendacao:Pesos:Proximidad não corresponde a nenhum critério.")]
    public void Peso_invalido_impede_a_api_de_subir(string criterio, string peso, string mensagem)
    {
        using var malConfigurada = api.WithWebHostBuilder(host => host.UseSetting($"Recomendacao:Pesos:{criterio}", peso));

        var erro = Assert.Throws<OptionsValidationException>(() => malConfigurada.CreateClient());

        Assert.Contains(mensagem, erro.Message);
    }

    private static Veiculo Veiculo(
        TipoDeVeiculo tipo,
        decimal pesoKg = 10_000,
        decimal volumeM3 = 50,
        double latitude = -12.54,
        bool ativo = true) =>
        FreteHub.Alocacao.Domain.Veiculo.De(new RetratoDoVeiculo(Guid.NewGuid(), 1, tipo, pesoKg, volumeM3, latitude, -55.72, ativo));
}
