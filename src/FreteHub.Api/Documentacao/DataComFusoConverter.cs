using System.Text.Json;
using System.Text.Json.Serialization;

namespace FreteHub.Api.Documentacao;

/// <summary>
/// Data sem fuso vale como UTC. O padrão do .NET usaria o fuso do servidor,
/// e o mesmo payload significaria horários diferentes em máquinas diferentes.
/// </summary>
public sealed class DataComFusoConverter : JsonConverter<DateTimeOffset>
{
    public override DateTimeOffset Read(ref Utf8JsonReader leitor, Type tipo, JsonSerializerOptions opcoes) =>
        leitor.TryGetDateTime(out var data) && data.Kind == DateTimeKind.Unspecified
            ? new DateTimeOffset(data, TimeSpan.Zero)
            : leitor.GetDateTimeOffset();

    public override void Write(Utf8JsonWriter escritor, DateTimeOffset data, JsonSerializerOptions opcoes) =>
        escritor.WriteStringValue(data);
}
