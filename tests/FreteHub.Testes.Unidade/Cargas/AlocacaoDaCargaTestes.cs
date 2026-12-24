using FreteHub.Cargas.Domain;
using static FreteHub.Cargas.Domain.StatusDaCarga;

namespace FreteHub.Testes.Unidade.Cargas;

/// <summary>Avisos da Alocação, na ordem certa, repetidos e fora de ordem.</summary>
public class AlocacaoDaCargaTestes
{
    private static readonly Guid Primeira = Guid.NewGuid();
    private static readonly Guid Segunda = Guid.NewGuid();

    private readonly Carga _carga = CargaDeTeste.Publicar();

    [Fact]
    public void Confirmacao_aloca_e_cancelamento_devolve_a_publicada()
    {
        _carga.ConfirmarAlocacao(Primeira, 1);
        Assert.Equal((Alocada, Primeira), (_carga.Status, _carga.AlocacaoId));

        _carga.CancelarAlocacao(1);
        Assert.Equal((Publicada, null), (_carga.Status, _carga.AlocacaoId));
    }

    [Fact]
    public void Confirmacao_repetida_depois_do_cancelamento_nao_realoca()
    {
        _carga.ConfirmarAlocacao(Primeira, 1);
        _carga.CancelarAlocacao(1);

        _carga.ConfirmarAlocacao(Primeira, 1);

        Assert.Equal(Publicada, _carga.Status);
    }

    [Fact]
    public void Cancelamento_que_chega_antes_da_confirmacao_prevalece()
    {
        _carga.CancelarAlocacao(1);
        _carga.ConfirmarAlocacao(Primeira, 1);

        Assert.Equal(Publicada, _carga.Status);
    }

    [Fact]
    public void Cancelamento_atrasado_da_primeira_nao_derruba_a_segunda()
    {
        _carga.ConfirmarAlocacao(Primeira, 1);
        _carga.ConfirmarAlocacao(Segunda, 2);

        _carga.CancelarAlocacao(1);

        Assert.Equal((Alocada, Segunda), (_carga.Status, _carga.AlocacaoId));
    }

    [Fact]
    public void Confirmacao_atrasada_da_primeira_nao_substitui_a_segunda()
    {
        _carga.ConfirmarAlocacao(Segunda, 2);

        _carga.ConfirmarAlocacao(Primeira, 1);

        Assert.Equal(Segunda, _carga.AlocacaoId);
    }

    [Theory]
    [InlineData(Entregue)]
    [InlineData(Cancelada)]
    public void Carga_encerrada_ignora_qualquer_aviso(StatusDaCarga encerrada)
    {
        var carga = CargaDeTeste.Em(encerrada);

        carga.ConfirmarAlocacao(Segunda, 9);
        carga.CancelarAlocacao(9);

        Assert.Equal(encerrada, carga.Status);
    }

    [Fact]
    public void Qualquer_ordem_de_chegada_leva_ao_mesmo_estado()
    {
        // Alocada, desalocada e realocada: o estado certo é estar na segunda alocação.
        Action<Carga>[] avisos =
        [
            carga => carga.ConfirmarAlocacao(Primeira, 1),
            carga => carga.CancelarAlocacao(1),
            carga => carga.ConfirmarAlocacao(Segunda, 2)
        ];

        foreach (var ordem in Permutar(avisos))
        {
            var carga = CargaDeTeste.Publicar();

            // Cada aviso chega duas vezes.
            foreach (var aviso in ordem.Concat(ordem))
            {
                aviso(carga);
            }

            Assert.Equal((Alocada, Segunda), (carga.Status, carga.AlocacaoId));
        }
    }

    private static IEnumerable<T[]> Permutar<T>(T[] itens) => itens.Length <= 1
        ? [itens]
        : itens.SelectMany((item, posicao) =>
            Permutar(itens.Where((_, outra) => outra != posicao).ToArray()).Select(resto => (T[])[item, .. resto]));
}
