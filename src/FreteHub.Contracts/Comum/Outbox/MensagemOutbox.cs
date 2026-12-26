using System.Text.Json;
using System.Text.Json.Serialization;
using FreteHub.Contracts.Eventos;

namespace FreteHub.Contracts.Comum.Outbox;

/// <summary>
/// Evento de integração à espera de despacho. Cada contexto grava a sua na mesma transação da mudança que a originou.
/// </summary>
public sealed class MensagemOutbox
{
    public const int LimiteDeTentativas = 10;

    private static readonly TimeSpan EsperaMaxima = TimeSpan.FromMinutes(5);

    private static readonly Dictionary<string, Type> TiposDeEvento = typeof(IEventoDeIntegracao).Assembly.GetTypes()
        .Where(tipo => tipo.IsClass && tipo.IsAssignableTo(typeof(IEventoDeIntegracao)))
        .ToDictionary(tipo => tipo.Name);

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

    /// <summary>Requisição que deu origem ao evento. Nulo quando não houve uma, como no seed.</summary>
    public string? CorrelacaoId { get; private set; }

    public static MensagemOutbox De(IEventoDeIntegracao evento, DateTimeOffset ocorridoEm) => new()
    {
        Tipo = evento.GetType().Name,
        Conteudo = JsonSerializer.Serialize(evento, evento.GetType(), Formato),
        OcorridoEm = ocorridoEm,
        CorrelacaoId = Correlacao.Atual
    };

    /// <summary>Passou do limite de tentativas. Fica guardada com o último erro, à espera de alguém que a examine.</summary>
    public bool Esgotada => Tentativas >= LimiteDeTentativas;

    public IEventoDeIntegracao Abrir() =>
        TiposDeEvento.TryGetValue(Tipo, out var tipo)
            ? (IEventoDeIntegracao)JsonSerializer.Deserialize(Conteudo, tipo, Formato)!
            : throw new InvalidOperationException($"O evento {Tipo} não existe nos contratos.");

    public void MarcarComoProcessada(DateTimeOffset agora) => ProcessadoEm = agora;

    /// <summary>Agenda a próxima tentativa. A espera dobra a cada falha, para dar tempo de o problema passar.</summary>
    public void RegistrarFalha(string erro, DateTimeOffset agora)
    {
        Tentativas++;
        UltimoErro = erro;

        var espera = TimeSpan.FromSeconds(Math.Pow(2, Tentativas));
        ProximaTentativaEm = agora + (espera < EsperaMaxima ? espera : EsperaMaxima);
    }
}
