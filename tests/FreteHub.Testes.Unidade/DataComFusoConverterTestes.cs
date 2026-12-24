using System.Text.Json;
using FreteHub.Api.Documentacao;

namespace FreteHub.Testes.Unidade;

public class DataComFusoConverterTestes
{
    private static readonly JsonSerializerOptions Opcoes = new() { Converters = { new DataComFusoConverter() } };

    [Theory]
    [InlineData("2027-01-10T12:00:00Z")]
    [InlineData("2027-01-10T12:00:00")]
    [InlineData("2027-01-10T09:00:00-03:00")]
    public void Data_sem_fuso_vale_como_utc(string data)
    {
        var lida = JsonSerializer.Deserialize<DateTimeOffset>($"\"{data}\"", Opcoes);

        Assert.Equal(new DateTimeOffset(2027, 1, 10, 12, 0, 0, TimeSpan.Zero), lida);
    }

    [Theory]
    [InlineData("\"amanhã\"")]
    [InlineData("10")]
    public void Valor_que_nao_e_data_e_erro_de_leitura(string json) =>
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<DateTimeOffset>(json, Opcoes));
}
