using FreteHub.Cargas.Infra;
using FreteHub.Testes.Integracao.Infra;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FreteHub.Testes.Integracao.Cargas;

public static class OutboxDeCargas
{
    /// <summary>Tipos dos eventos gravados para uma carga, na ordem.</summary>
    public static async Task<string[]> EventosDaCargaAsync(this FreteHubApi api, Guid cargaId)
    {
        await using var escopo = api.Services.CreateAsyncScope();

        return await escopo.ServiceProvider.GetRequiredService<CargasDbContext>().Outbox
            .Where(mensagem => EF.Functions.JsonContains(mensagem.Conteudo, $$$"""{"Carga":{"CargaId":"{{{cargaId}}}"}}"""))
            .OrderBy(mensagem => mensagem.Id)
            .Select(mensagem => mensagem.Tipo)
            .ToArrayAsync(TestContext.Current.CancellationToken);
    }
}
