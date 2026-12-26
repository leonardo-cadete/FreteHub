using FreteHub.Cargas.Domain;
using FreteHub.Contracts.Comum.Erros;

namespace FreteHub.Testes.Unidade.Cargas;

public class ValueObjectsTestes
{
    private static readonly DateTimeOffset MeioDia = new(2027, 1, 10, 12, 0, 0, TimeSpan.Zero);

    [Theory]
    [InlineData(0)]
    [InlineData(-0.001)]
    public void Peso_e_volume_devem_ser_maiores_que_zero(decimal valor)
    {
        Assert.Throws<RegraDeNegocioException>(() => new Peso(valor));
        Assert.Throws<RegraDeNegocioException>(() => new Volume(valor));
    }

    [Fact]
    public void Pesos_iguais_sao_o_mesmo_valor() => Assert.Equal(new Peso(10), new Peso(10.000m));

    [Theory]
    [InlineData(-90, -180)]
    [InlineData(90, 180)]
    public void Coordenada_aceita_os_extremos(double latitude, double longitude)
    {
        var coordenada = new Coordenada(latitude, longitude);

        Assert.Equal((latitude, longitude), (coordenada.Latitude, coordenada.Longitude));
    }

    [Theory]
    [InlineData(90.0001, 0)]
    [InlineData(-90.0001, 0)]
    [InlineData(0, 180.0001)]
    [InlineData(0, -180.0001)]
    [InlineData(double.NaN, 0)]
    [InlineData(0, double.NaN)]
    public void Coordenada_recusa_o_que_nao_existe_no_mapa(double latitude, double longitude) =>
        Assert.Throws<RegraDeNegocioException>(() => new Coordenada(latitude, longitude));

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void Local_exige_cidade(string cidade) =>
        Assert.Throws<RegraDeNegocioException>(() => new Local(cidade, new Coordenada(0, 0)));

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Janela_deve_terminar_depois_do_inicio(int duracaoEmHoras) =>
        Assert.Throws<RegraDeNegocioException>(() => new JanelaDeColeta(MeioDia, MeioDia.AddHours(duracaoEmHoras)));

    [Fact]
    public void Janela_menor_que_a_precisao_do_banco_e_recusada() =>
        Assert.Throws<RegraDeNegocioException>(() => new JanelaDeColeta(MeioDia.AddTicks(1), MeioDia.AddTicks(2)));

    [Fact]
    public void Janela_e_guardada_em_utc()
    {
        var brasilia = TimeSpan.FromHours(-3);

        var janela = new JanelaDeColeta(MeioDia.ToOffset(brasilia), MeioDia.AddHours(4).ToOffset(brasilia));

        Assert.Equal(TimeSpan.Zero, janela.Inicio.Offset);
        Assert.Equal(MeioDia, janela.Inicio);
    }
}
