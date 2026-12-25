using FreteHub.Contracts.Comum.Outbox;
using FreteHub.Contracts.Eventos;
using FreteHub.Contracts.Eventos.Alocacao;
using FreteHub.Contracts.Eventos.Cargas;
using FreteHub.Contracts.Eventos.Frota;

namespace FreteHub.Testes.Unidade;

public class MensagemOutboxTestes
{
    private static readonly DateTimeOffset Agora = new(2027, 1, 10, 12, 0, 0, TimeSpan.Zero);
    private static readonly RetratoDoVeiculo Veiculo = new(Guid.NewGuid(), 3, TipoDeVeiculo.Sider, 10_000.5m, 50, -23.55, -46.63, Ativo: true);
    private static readonly RetratoDaCarga Carga = new(Guid.NewGuid(), TipoDeCarga.Granel, 1_000, 5.25m, -12.54, -55.72);

    public static TheoryData<IEventoDeIntegracao> Eventos =>
    [
        new VeiculoCadastrado(Veiculo),
        new VeiculoAlterado(Veiculo),
        new VeiculoInativado(Veiculo),
        new CargaPublicada(Carga),
        new CargaCancelada(Carga),
        new CargaEntregue(Carga),
        new AlocacaoConfirmada(Guid.NewGuid(), Carga.CargaId, 2),
        new AlocacaoCancelada(Guid.NewGuid(), Carga.CargaId, 2)
    ];

    [Theory]
    [MemberData(nameof(Eventos), DisableDiscoveryEnumeration = true)]
    public void Evento_reaberto_e_igual_ao_gravado(IEventoDeIntegracao evento) =>
        Assert.Equal(evento, MensagemOutbox.De(evento, Agora).Abrir());

    [Fact]
    public void Espera_dobra_a_cada_falha_ate_o_maximo_de_cinco_minutos()
    {
        var mensagem = MensagemOutbox.De(new CargaPublicada(Carga), Agora);

        var esperas = Enumerable.Range(1, MensagemOutbox.LimiteDeTentativas).Select(_ =>
        {
            mensagem.RegistrarFalha("banco fora do ar", Agora);
            return (mensagem.ProximaTentativaEm!.Value - Agora).TotalSeconds;
        });

        Assert.Equal([2, 4, 8, 16, 32, 64, 128, 256, 300, 300], esperas);
        Assert.True(mensagem.Esgotada);
    }
}
