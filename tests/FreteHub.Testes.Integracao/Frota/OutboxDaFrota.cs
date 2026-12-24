using System.Text.Json;
using FreteHub.Frota.Infra;
using FreteHub.Testes.Integracao.Infra;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FreteHub.Testes.Integracao.Frota;

public static class OutboxDaFrota
{
    /// <summary>Eventos gravados para um veículo, na ordem, como "VeiculoAlterado v2".</summary>
    public static async Task<string[]> EventosDoVeiculoAsync(this FreteHubApi api, Guid veiculoId)
    {
        await using var escopo = api.Services.CreateAsyncScope();

        var mensagens = await escopo.ServiceProvider.GetRequiredService<FrotaDbContext>().Outbox
            .Where(mensagem => EF.Functions.JsonContains(mensagem.Conteudo, $$$"""{"Veiculo":{"VeiculoId":"{{{veiculoId}}}"}}"""))
            .OrderBy(mensagem => mensagem.Id)
            .ToListAsync(TestContext.Current.CancellationToken);

        return [.. mensagens.Select(mensagem => $"{mensagem.Tipo} v{VersaoEm(mensagem.Conteudo)}")];
    }

    private static int VersaoEm(string conteudo) =>
        JsonDocument.Parse(conteudo).RootElement.GetProperty("Veiculo").GetProperty("Versao").GetInt32();
}
