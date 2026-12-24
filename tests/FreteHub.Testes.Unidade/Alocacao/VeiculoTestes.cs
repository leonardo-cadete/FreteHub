using FreteHub.Alocacao.Domain;
using FreteHub.Contracts.Eventos.Frota;

namespace FreteHub.Testes.Unidade.Alocacao;

public class VeiculoTestes
{
    private static readonly RetratoDoVeiculo Primeiro = new(
        Guid.NewGuid(), Versao: 1, TipoDeVeiculo.Sider, CapacidadePesoKg: 10_000, CapacidadeVolumeM3: 50, -23.55, -46.63, Ativo: true);

    [Fact]
    public void Retrato_mais_novo_substitui_todos_os_dados()
    {
        var veiculo = Veiculo.De(Primeiro);

        veiculo.Atualizar(new RetratoDoVeiculo(Primeiro.VeiculoId, 2, TipoDeVeiculo.Bau, 8_000, 40, -12.54, -55.72, Ativo: false));

        Assert.Equal(2, veiculo.Versao);
        Assert.Equal(TipoDeVeiculo.Bau, veiculo.Tipo);
        Assert.Equal(new Medida(8_000, 40), veiculo.Capacidade);
        Assert.Equal(new Coordenada(-12.54, -55.72), veiculo.Posicao);
        Assert.False(veiculo.Ativo);
    }

    [Theory]
    [InlineData(2)]
    [InlineData(3)]
    public void Retrato_atrasado_ou_repetido_e_ignorado(int versao)
    {
        var veiculo = Veiculo.De(Primeiro with { Versao = 3, Ativo = false });

        veiculo.Atualizar(Primeiro with { Versao = versao, Ativo = true });

        Assert.Equal(3, veiculo.Versao);
        Assert.False(veiculo.Ativo);
    }
}
