using System.Net;
using System.Net.Http.Json;
using FreteHub.Testes.Integracao.Infra;

namespace FreteHub.Testes.Integracao.Cargas;

/// <summary>Payload de uma carga válida. Cada teste muda só o campo que interessa.</summary>
public sealed record CargaDeTeste
{
    public LocalDeTeste? Origem { get; init; } = new("Sorriso", -12.54, -55.72);
    public LocalDeTeste? Destino { get; init; } = new("Santos", -23.96, -46.33);
    public decimal PesoKg { get; init; } = 1_000;
    public decimal VolumeM3 { get; init; } = 5;
    public string Tipo { get; init; } = "Seca";
    public JanelaDeTeste? JanelaDeColeta { get; init; } = new(DateTimeOffset.UtcNow.AddDays(1), DateTimeOffset.UtcNow.AddDays(2));

    public async Task<Guid> PublicarAsync(HttpClient embarcador)
    {
        var carga = await EnviarAsync(embarcador, chave: Guid.NewGuid().ToString()).LerAsync(HttpStatusCode.Created);

        return carga.GetProperty("id").GetGuid();
    }

    public Task<HttpResponseMessage> EnviarAsync(HttpClient embarcador, string? chave)
    {
        var requisicao = new HttpRequestMessage(HttpMethod.Post, "/cargas") { Content = JsonContent.Create(this) };
        if (chave is not null)
        {
            requisicao.Headers.Add("Idempotency-Key", chave);
        }

        return embarcador.SendAsync(requisicao, TestContext.Current.CancellationToken);
    }
}
