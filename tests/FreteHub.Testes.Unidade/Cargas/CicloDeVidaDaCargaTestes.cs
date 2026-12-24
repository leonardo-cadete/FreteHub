using FreteHub.Cargas.Domain;
using FreteHub.Contracts.Comum.Erros;
using static FreteHub.Cargas.Domain.StatusDaCarga;

namespace FreteHub.Testes.Unidade.Cargas;

public class CicloDeVidaDaCargaTestes
{
    [Fact]
    public void Carga_nasce_publicada_e_sem_alocacao()
    {
        var carga = CargaDeTeste.Publicar();

        Assert.Equal(Publicada, carga.Status);
        Assert.Null(carga.AlocacaoId);
    }

    [Fact]
    public void Origem_e_destino_no_mesmo_ponto_sao_recusados_mesmo_com_nomes_diferentes()
    {
        var destino = new Local("Outro nome", CargaDeTeste.Dados.Origem.Coordenada);

        Assert.Throws<RegraDeNegocioException>(() => CargaDeTeste.Publicar(CargaDeTeste.Dados with { Destino = destino }));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Janela_deve_comecar_no_futuro(int segundos)
    {
        var janela = new JanelaDeColeta(CargaDeTeste.Agora.AddSeconds(segundos), CargaDeTeste.Agora.AddDays(1));

        Assert.Throws<RegraDeNegocioException>(() => CargaDeTeste.Publicar(CargaDeTeste.Dados with { Janela = janela }));
    }

    [Theory]
    [InlineData(Publicada, true)]
    [InlineData(Alocada, true)]
    [InlineData(Cancelada, false)]
    public void Cancelar_leva_a_cancelada_e_informa_se_mudou(StatusDaCarga de, bool mudou)
    {
        var carga = CargaDeTeste.Em(de);

        Assert.Equal(mudou, carga.Cancelar());
        Assert.Equal(Cancelada, carga.Status);
        Assert.Null(carga.AlocacaoId);
    }

    [Fact]
    public void Carga_entregue_nao_pode_ser_cancelada()
    {
        var carga = CargaDeTeste.Em(Entregue);

        Assert.Throws<RegraDeNegocioException>(() => carga.Cancelar());
        Assert.Equal(Entregue, carga.Status);
    }

    [Theory]
    [InlineData(Alocada, true)]
    [InlineData(Entregue, false)]
    public void Entregar_leva_a_entregue_e_informa_se_mudou(StatusDaCarga de, bool mudou)
    {
        var carga = CargaDeTeste.Em(de);

        Assert.Equal(mudou, carga.Entregar());
        Assert.Equal(Entregue, carga.Status);
    }

    [Theory]
    [InlineData(Publicada)]
    [InlineData(Cancelada)]
    public void So_carga_alocada_pode_ser_entregue(StatusDaCarga de)
    {
        var carga = CargaDeTeste.Em(de);

        Assert.Throws<RegraDeNegocioException>(() => carga.Entregar());
        Assert.Equal(de, carga.Status);
    }
}
