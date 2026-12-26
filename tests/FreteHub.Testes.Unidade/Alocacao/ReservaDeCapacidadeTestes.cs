using FreteHub.Alocacao.Domain;
using FreteHub.Contracts.Comum.Erros;
using FreteHub.Contracts.Eventos.Cargas;
using FreteHub.Contracts.Eventos.Frota;
using static FreteHub.Testes.Unidade.Alocacao.Exemplos;

namespace FreteHub.Testes.Unidade.Alocacao;

public class ReservaDeCapacidadeTestes
{
    [Fact]
    public void Reservas_se_somam_ate_o_limite_exato()
    {
        var veiculo = Veiculo(pesoKg: 10_000, volumeM3: 50);

        veiculo.Reservar(Carga(pesoKg: 6_000, volumeM3: 20));
        veiculo.Reservar(Carga(pesoKg: 4_000, volumeM3: 30));

        Assert.Equal(veiculo.Capacidade, veiculo.Reservado);
    }

    [Theory]
    [InlineData(4_000.001, 1)]
    [InlineData(1, 30.001)]
    public void Basta_nao_caber_em_uma_das_medidas_para_ser_recusada(decimal pesoKg, decimal volumeM3)
    {
        var veiculo = Veiculo(pesoKg: 10_000, volumeM3: 50);
        veiculo.Reservar(Carga(pesoKg: 6_000, volumeM3: 20));

        Assert.Throws<ConflitoException>(() => veiculo.Reservar(Carga(pesoKg, volumeM3)));

        Assert.Equal(new Medida(6_000, 20), veiculo.Reservado);
    }

    [Fact]
    public void Veiculo_inativo_nao_recebe_carga() =>
        Assert.Throws<RegraDeNegocioException>(() => Veiculo(ativo: false).Reservar(Carga()));

    [Theory]
    [InlineData(TipoDeCarga.Seca, TipoDeVeiculo.Bau, true)]
    [InlineData(TipoDeCarga.Seca, TipoDeVeiculo.Sider, true)]
    [InlineData(TipoDeCarga.Seca, TipoDeVeiculo.Refrigerado, true)]
    [InlineData(TipoDeCarga.Seca, TipoDeVeiculo.Graneleiro, false)]
    [InlineData(TipoDeCarga.Granel, TipoDeVeiculo.Bau, false)]
    [InlineData(TipoDeCarga.Granel, TipoDeVeiculo.Sider, false)]
    [InlineData(TipoDeCarga.Granel, TipoDeVeiculo.Refrigerado, false)]
    [InlineData(TipoDeCarga.Granel, TipoDeVeiculo.Graneleiro, true)]
    [InlineData(TipoDeCarga.Refrigerada, TipoDeVeiculo.Bau, false)]
    [InlineData(TipoDeCarga.Refrigerada, TipoDeVeiculo.Sider, false)]
    [InlineData(TipoDeCarga.Refrigerada, TipoDeVeiculo.Refrigerado, true)]
    [InlineData(TipoDeCarga.Refrigerada, TipoDeVeiculo.Graneleiro, false)]
    public void Tipo_do_veiculo_deve_servir_para_a_carga(TipoDeCarga carga, TipoDeVeiculo veiculo, bool compativel)
    {
        var erro = Record.Exception(() => Veiculo(tipo: veiculo).Reservar(Carga(tipo: carga)));

        Assert.Equal(compativel ? null : typeof(RegraDeNegocioException), erro?.GetType());
    }

    [Fact]
    public void Perguntar_se_pode_levar_responde_sem_reservar()
    {
        var veiculo = Veiculo(pesoKg: 10_000);

        Assert.True(veiculo.PodeLevar(Carga(pesoKg: 10_000)));
        Assert.False(veiculo.PodeLevar(Carga(pesoKg: 10_001)));
        Assert.False(veiculo.PodeLevar(Carga(tipo: TipoDeCarga.Granel)));
        Assert.False(Veiculo(ativo: false).PodeLevar(Carga()));
        Assert.Equal(Medida.Zero, veiculo.Reservado);
    }

    [Fact]
    public void Capacidade_reduzida_abaixo_do_reservado_mantem_as_reservas_e_recusa_novas()
    {
        var veiculo = Veiculo(pesoKg: 10_000);
        veiculo.Reservar(Carga(pesoKg: 8_000));

        veiculo.Atualizar(new RetratoDoVeiculo(veiculo.Id, 2, TipoDeVeiculo.Sider, 5_000, 50, 0, 0, Ativo: true));

        Assert.Equal(8_000, veiculo.Reservado.PesoKg);
        Assert.Throws<ConflitoException>(() => veiculo.Reservar(Carga(pesoKg: 1)));
    }
}
