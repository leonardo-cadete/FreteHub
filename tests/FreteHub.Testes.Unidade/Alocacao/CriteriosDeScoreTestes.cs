using FreteHub.Alocacao.Domain;
using FreteHub.Alocacao.Domain.Score;
using static FreteHub.Testes.Unidade.Alocacao.Exemplos;

namespace FreteHub.Testes.Unidade.Alocacao;

public class CriteriosDeScoreTestes
{
    // Um grau de latitude são 111,19 km. A origem da carga de exemplo fica na latitude -12,54.
    [Theory]
    [InlineData(-12.54, 100, "0 km")]
    [InlineData(-13.54, 77.76, "111 km")]
    [InlineData(-14.54, 55.52, "222 km")]
    [InlineData(-22.54, 0, "1112 km")]
    public void Proximidade_cai_com_a_distancia_e_zera_aos_500_km(double latitude, decimal nota, string trecho)
    {
        var avaliacao = new Proximidade().Avaliar(Carga(), Veiculo(latitude: latitude));

        Assert.Equal(nota, avaliacao.Nota, precision: 2);
        Assert.Contains(trecho, avaliacao.Explicacao);
    }

    [Theory]
    [InlineData(2_000, 10, 50, "50%")]
    [InlineData(1_000, 45, 95, "95%")]
    [InlineData(7_000, 5, 100, "100%")]
    public void Aproveitamento_e_a_maior_ocupacao_contando_o_que_ja_estava_reservado(decimal pesoKg, decimal volumeM3, decimal nota, string trecho)
    {
        var veiculo = Veiculo(pesoKg: 10_000, volumeM3: 50);
        veiculo.Reservar(Carga(pesoKg: 3_000, volumeM3: 2.5m));

        var avaliacao = new Aproveitamento().Avaliar(Carga(pesoKg, volumeM3), veiculo);

        Assert.Equal(nota, avaliacao.Nota);
        Assert.Contains(trecho, avaliacao.Explicacao);
    }

    [Theory]
    [InlineData(5_000, 25, 100)]
    [InlineData(8_000, 10, 40)]
    [InlineData(2_000, 40, 40)]
    public void Equilibrio_cai_com_a_diferenca_entre_peso_e_volume(decimal pesoKg, decimal volumeM3, decimal nota)
    {
        var avaliacao = new Equilibrio().Avaliar(Carga(pesoKg, volumeM3), Veiculo(pesoKg: 10_000, volumeM3: 50));

        Assert.Equal(nota, avaliacao.Nota);
    }

    [Theory]
    [InlineData(-23.5505, -46.6333, -22.9068, -43.1729, 361)]
    [InlineData(0, 179.5, 0, -179.5, 111)]
    [InlineData(0, 0, 0, 180, 20_015)]
    public void Distancia_segue_a_curvatura_da_terra(double latitude1, double longitude1, double latitude2, double longitude2, double km)
    {
        var distancia = new Coordenada(latitude1, longitude1).DistanciaEmKmAte(new Coordenada(latitude2, longitude2));

        Assert.Equal(km, distancia, tolerance: 1);
    }
}
