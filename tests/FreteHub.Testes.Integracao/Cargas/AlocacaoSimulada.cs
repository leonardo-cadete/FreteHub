using FreteHub.Cargas.Infra;
using FreteHub.Testes.Integracao.Infra;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FreteHub.Testes.Integracao.Cargas;

public static class AlocacaoSimulada
{
    /// <summary>Leva a carga a Alocada sem passar pela Alocação, para testar Cargas isoladamente.</summary>
    public static async Task ConfirmarAlocacaoAsync(this FreteHubApi api, Guid cargaId)
    {
        await using var escopo = api.Services.CreateAsyncScope();
        var contexto = escopo.ServiceProvider.GetRequiredService<CargasDbContext>();

        var carga = await contexto.Cargas.SingleAsync(c => c.Id == cargaId, TestContext.Current.CancellationToken);
        carga.ConfirmarAlocacao(Guid.NewGuid(), numero: 1);
        await contexto.SaveChangesAsync(TestContext.Current.CancellationToken);
    }
}
