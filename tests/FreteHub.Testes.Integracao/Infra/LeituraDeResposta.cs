using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace FreteHub.Testes.Integracao.Infra;

public static class LeituraDeResposta
{
    /// <summary>Confere o status e devolve o corpo. Na divergência, o corpo aparece na falha.</summary>
    public static async Task<JsonElement> LerAsync(this HttpResponseMessage resposta, HttpStatusCode esperado)
    {
        var corpo = await resposta.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        Assert.True(resposta.StatusCode == esperado, $"Esperava {esperado}, veio {resposta.StatusCode}: {corpo}");

        return corpo.Length == 0 ? default : JsonDocument.Parse(corpo).RootElement;
    }

    public static async Task<JsonElement> LerAsync(this Task<HttpResponseMessage> resposta, HttpStatusCode esperado) =>
        await (await resposta).LerAsync(esperado);

    public static Task<HttpResponseMessage> PostarAsync(this HttpClient cliente, string rota, object? corpo = null) =>
        cliente.PostAsJsonAsync(rota, corpo ?? new { }, TestContext.Current.CancellationToken);

    public static Task<HttpResponseMessage> BuscarAsync(this HttpClient cliente, string rota) =>
        cliente.GetAsync(rota, TestContext.Current.CancellationToken);
}
