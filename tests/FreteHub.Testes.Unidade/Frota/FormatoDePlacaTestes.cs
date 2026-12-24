using FreteHub.Frota.Domain;

namespace FreteHub.Testes.Unidade.Frota;

public class FormatoDePlacaTestes
{
    [Theory]
    [InlineData("ABC-1234")]
    [InlineData("ABC1D23")]
    [InlineData("abc1d23")]
    public void Aceita_formato_antigo_e_mercosul(string placa) => Assert.True(FormatoDePlaca.Aceita(placa));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("ABC1234")]
    [InlineData("ABC-1D23")]
    [InlineData("AB-12345")]
    [InlineData("ABC-1234\n")]
    public void Recusa_o_que_foge_dos_dois_formatos(string? placa) => Assert.False(FormatoDePlaca.Aceita(placa));
}
