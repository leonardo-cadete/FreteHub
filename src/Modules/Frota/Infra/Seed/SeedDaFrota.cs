using FreteHub.Contracts.Comum.Outbox;
using FreteHub.Contracts.Eventos.Frota;
using FreteHub.Frota.Domain;
using Microsoft.EntityFrameworkCore;

namespace FreteHub.Frota.Infra.Seed;

/// <summary>
/// Frota de demonstração, sempre a mesma: os ids são sequenciais e o sorteio tem semente fixa.
/// Cada veículo grava também o seu evento, e é por ele que a Alocação fica sabendo.
/// </summary>
internal static class SeedDaFrota
{
    private const int Quantidade = 5_000;

    /// <summary>As transportadoras dos usuários de desenvolvimento.</summary>
    private static readonly Guid[] Transportadoras =
    [
        new("a0000000-0000-0000-0000-000000000001"),
        new("a0000000-0000-0000-0000-000000000002")
    ];

    /// <summary>Polos de carga pelo Brasil. Os veículos se espalham ao redor deles.</summary>
    private static readonly (double Latitude, double Longitude)[] Polos =
    [
        (-23.55, -46.63), // São Paulo
        (-23.96, -46.33), // Santos
        (-22.91, -43.17), // Rio de Janeiro
        (-19.92, -43.94), // Belo Horizonte
        (-25.43, -49.27), // Curitiba
        (-30.03, -51.23), // Porto Alegre
        (-16.69, -49.26), // Goiânia
        (-12.54, -55.72), // Sorriso
        (-15.60, -56.10), // Cuiabá
        (-12.97, -38.50), // Salvador
        (-8.05, -34.88), // Recife
        (-3.73, -38.53) // Fortaleza
    ];

    public static async Task CarregarAsync(DbContext frota, TimeProvider relogio, CancellationToken cancellationToken)
    {
        if (await frota.Set<Veiculo>().AnyAsync(veiculo => veiculo.Id == IdDoVeiculo(1), cancellationToken))
        {
            return;
        }

        var sorteio = new Random(2026);
        var agora = relogio.GetUtcNow();

        foreach (var numero in Enumerable.Range(1, Quantidade))
        {
            var veiculo = Sortear(numero, sorteio);

            frota.Add(veiculo);
            frota.Add(MensagemOutbox.De(new VeiculoCadastrado(veiculo.Retratar()), agora));
        }

        await frota.SaveChangesAsync(cancellationToken);
    }

    private static Guid IdDoVeiculo(int numero) => new($"f0000000-0000-0000-0000-{numero:d12}");

    private static Veiculo Sortear(int numero, Random sorteio)
    {
        var perfil = PerfilDeVeiculo.Todos[sorteio.Next(PerfilDeVeiculo.Todos.Length)];
        var polo = Polos[sorteio.Next(Polos.Length)];

        return new Veiculo
        {
            Id = IdDoVeiculo(numero),
            TransportadoraId = Transportadoras[numero % Transportadoras.Length],
            Placa = $"FRT-{numero:d4}",
            Tipo = perfil.Tipo,
            CapacidadePesoKg = sorteio.Next(perfil.MenorPesoT, perfil.MaiorPesoT + 1) * 1_000,
            CapacidadeVolumeM3 = sorteio.Next(perfil.MenorVolumeM3, perfil.MaiorVolumeM3 + 1),
            Latitude = Math.Round(polo.Latitude + Desvio(sorteio), 4),
            Longitude = Math.Round(polo.Longitude + Desvio(sorteio), 4),
            Status = sorteio.Next(20) == 0 ? StatusDoVeiculo.Inativo : StatusDoVeiculo.Ativo,
            Versao = 1
        };
    }

    // Até dois graus para cada lado, pouco mais de 200 km.
    private static double Desvio(Random sorteio) => sorteio.NextDouble() * 4 - 2;
}
