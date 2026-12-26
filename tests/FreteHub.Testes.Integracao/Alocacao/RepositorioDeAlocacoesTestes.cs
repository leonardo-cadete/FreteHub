using FreteHub.Alocacao.Domain;
using FreteHub.Testes.Integracao.Infra;
using Microsoft.Extensions.DependencyInjection;

namespace FreteHub.Testes.Integracao.Alocacao;

public class RepositorioDeAlocacoesTestes(FreteHubApi api)
{
    [Fact]
    public async Task Cada_transacao_le_de_novo_o_que_outro_pedido_mudou()
    {
        var cargaId = await api.CriarCargaAsync();
        await using var escopo = api.Services.CreateAsyncScope();
        var repositorio = escopo.ServiceProvider.GetRequiredService<IRepositorioDeAlocacoes>();
        Assert.Equal(0, await UltimaAlocacaoAsync(repositorio, cargaId));

        await AlocarEmOutroPedidoAsync(cargaId);

        // Com o valor antigo, a próxima alocação repetiria o número 1, e Cargas a tomaria por um aviso repetido.
        Assert.Equal(1, await UltimaAlocacaoAsync(repositorio, cargaId));
    }

    private static async Task<int> UltimaAlocacaoAsync(IRepositorioDeAlocacoes repositorio, Guid cargaId)
    {
        await using var transacao = await repositorio.IniciarTransacaoAsync(TestContext.Current.CancellationToken);

        return (await repositorio.BloquearCargaAsync(cargaId, TestContext.Current.CancellationToken)).UltimaAlocacao;
    }

    private async Task AlocarEmOutroPedidoAsync(Guid cargaId)
    {
        var veiculoId = await api.CriarVeiculoAsync();
        var operador = await api.EntrarComoAsync("operador");

        (await operador.PostarAsync("/alocacoes", new { cargaId, veiculoId })).EnsureSuccessStatusCode();
    }
}
