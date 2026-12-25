using FreteHub.Alocacao.Domain;
using FreteHub.Contracts.Comum.Erros;
using static FreteHub.Testes.Unidade.Alocacao.Exemplos;
using Reserva = FreteHub.Alocacao.Domain.Alocacao;

namespace FreteHub.Testes.Unidade.Alocacao;

public class AlocacaoTestes
{
    [Fact]
    public void Cancelar_devolve_a_capacidade_uma_unica_vez()
    {
        var veiculo = Veiculo();
        Reserva.Reservar(Carga(pesoKg: 2_000), veiculo, Agora);
        var alocacao = Reserva.Reservar(Carga(pesoKg: 3_000), veiculo, Agora);

        Assert.True(alocacao.Cancelar(veiculo, Agora));
        Assert.False(alocacao.Cancelar(veiculo, Agora));

        Assert.Equal(StatusDaAlocacao.Cancelada, alocacao.Status);
        Assert.Equal(2_000, veiculo.Reservado.PesoKg);
    }

    [Fact]
    public void Encerrar_devolve_a_capacidade_uma_unica_vez()
    {
        var veiculo = Veiculo();
        var alocacao = Reserva.Reservar(Carga(), veiculo, Agora);

        alocacao.Encerrar(veiculo, Agora);
        alocacao.Encerrar(veiculo, Agora);

        Assert.Equal(StatusDaAlocacao.Encerrada, alocacao.Status);
        Assert.Equal(Medida.Zero, veiculo.Reservado);
    }

    [Fact]
    public void Alocacao_encerrada_pela_entrega_nao_pode_ser_cancelada()
    {
        var veiculo = Veiculo();
        var alocacao = Reserva.Reservar(Carga(), veiculo, Agora);
        alocacao.Encerrar(veiculo, Agora);

        Assert.Throws<RegraDeNegocioException>(() => alocacao.Cancelar(veiculo, Agora));
    }

    [Fact]
    public void Cada_realocacao_da_carga_recebe_um_numero_maior()
    {
        var carga = Carga();
        var veiculo = Veiculo();

        var primeira = Reserva.Reservar(carga, veiculo, Agora);
        primeira.Cancelar(veiculo, Agora);
        var segunda = Reserva.Reservar(carga, veiculo, Agora);

        Assert.Equal((1, 2), (primeira.Numero, segunda.Numero));
    }

    [Fact]
    public void Carga_encerrada_nao_e_alocada_nem_ocupa_o_veiculo()
    {
        var carga = Carga();
        var veiculo = Veiculo();
        carga.Encerrar();

        Assert.Throws<RegraDeNegocioException>(() => Reserva.Reservar(carga, veiculo, Agora));
        Assert.Equal(Medida.Zero, veiculo.Reservado);
    }

    [Fact]
    public void Capacidade_nao_e_devolvida_ao_veiculo_errado()
    {
        var alocacao = Reserva.Reservar(Carga(), Veiculo(), Agora);

        Assert.Throws<ArgumentException>(() => alocacao.Cancelar(Veiculo(), Agora));
    }
}
