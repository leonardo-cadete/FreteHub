using FreteHub.Cargas.Domain;
using FreteHub.Contracts.Comum.Outbox;
using FreteHub.Contracts.Eventos.Cargas;
using Microsoft.EntityFrameworkCore;

namespace FreteHub.Cargas.Infra.Seed;

/// <summary>Cargas de demonstração, publicadas pelas mesmas regras da API e com ids fixos.</summary>
internal static class SeedDeCargas
{
    /// <summary>Os embarcadores dos usuários de desenvolvimento.</summary>
    private static readonly Guid Embarcador1 = new("e0000000-0000-0000-0000-000000000001");
    private static readonly Guid Embarcador2 = new("e0000000-0000-0000-0000-000000000002");

    private static readonly Local SaoPaulo = Em("São Paulo", -23.55, -46.63);
    private static readonly Local Santos = Em("Santos", -23.96, -46.33);
    private static readonly Local RioDeJaneiro = Em("Rio de Janeiro", -22.91, -43.17);
    private static readonly Local BeloHorizonte = Em("Belo Horizonte", -19.92, -43.94);
    private static readonly Local Curitiba = Em("Curitiba", -25.43, -49.27);
    private static readonly Local Goiania = Em("Goiânia", -16.69, -49.26);
    private static readonly Local Sorriso = Em("Sorriso", -12.54, -55.72);
    private static readonly Local Recife = Em("Recife", -8.05, -34.88);

    private static readonly (Guid Embarcador, Local Origem, Local Destino, decimal PesoKg, decimal VolumeM3, TipoDeCarga Tipo)[] Cargas =
    [
        (Embarcador1, Sorriso, Santos, 30_000, 40, TipoDeCarga.Granel),
        (Embarcador1, Sorriso, Santos, 12_000, 16, TipoDeCarga.Granel),
        (Embarcador1, SaoPaulo, RioDeJaneiro, 8_000, 40, TipoDeCarga.Seca),
        (Embarcador1, SaoPaulo, BeloHorizonte, 3_500, 18, TipoDeCarga.Seca),
        (Embarcador1, Curitiba, SaoPaulo, 15_000, 45, TipoDeCarga.Refrigerada),
        (Embarcador1, Goiania, SaoPaulo, 22_000, 60, TipoDeCarga.Refrigerada),
        (Embarcador2, BeloHorizonte, Recife, 20_000, 90, TipoDeCarga.Seca),
        (Embarcador2, Recife, SaoPaulo, 6_000, 30, TipoDeCarga.Seca),
        (Embarcador2, RioDeJaneiro, Curitiba, 10_000, 55, TipoDeCarga.Seca),
        (Embarcador2, Goiania, Santos, 28_000, 38, TipoDeCarga.Granel)
    ];

    public static async Task CarregarAsync(DbContext contexto, TimeProvider relogio, CancellationToken cancellationToken)
    {
        if (await contexto.Set<Carga>().AnyAsync(carga => carga.Id == IdDaCarga(1), cancellationToken))
        {
            return;
        }

        var agora = relogio.GetUtcNow();
        var janela = new JanelaDeColeta(agora.AddDays(7), agora.AddDays(8));

        foreach (var (indice, item) in Cargas.Index())
        {
            var numero = indice + 1;
            var pedido = new PedidoDePublicacao($"seed-{numero}", "seed");
            var dados = new DadosDaCarga(item.Origem, item.Destino, new Peso(item.PesoKg), new Volume(item.VolumeM3), item.Tipo, janela);
            var carga = Carga.Publicar(IdDaCarga(numero), item.Embarcador, pedido, dados, agora);

            contexto.Add(carga);
            contexto.Add(MensagemOutbox.De(new CargaPublicada(carga.Retratar()), agora));
        }

        await contexto.SaveChangesAsync(cancellationToken);
    }

    private static Guid IdDaCarga(int numero) => new($"c0000000-0000-0000-0000-{numero:d12}");

    private static Local Em(string cidade, double latitude, double longitude) => new(cidade, new Coordenada(latitude, longitude));
}
