using System.Text.Json;
using System.Text.Json.Serialization;
using FreteHub.Contracts.Eventos;

namespace FreteHub.Contracts.Comum.Outbox;

/// <summary>
/// Evento de integração à espera de despacho. Cada contexto grava a sua na mesma transação da mudança que a originou.
/// </summary>
public sealed class MensagemOutbox
{
    private static readonly JsonSerializerOptions Formato = new() { Converters = { new JsonStringEnumConverter() } };

    private MensagemOutbox()
    {
    }

    public long Id { get; private set; }
    public string Tipo { get; private set; } = "";
    public string Conteudo { get; private set; } = "";
    public DateTimeOffset OcorridoEm { get; private set; }
    public DateTimeOffset? ProcessadoEm { get; private set; }
    public int Tentativas { get; private set; }
    public DateTimeOffset? ProximaTentativaEm { get; private set; }
    public string? UltimoErro { get; private set; }

    public static MensagemOutbox De(IEventoDeIntegracao evento, DateTimeOffset ocorridoEm) => new()
    {
        Tipo = evento.GetType().Name,
        Conteudo = JsonSerializer.Serialize(evento, evento.GetType(), Formato),
        OcorridoEm = ocorridoEm
    };
}
