using FreteHub.Alocacao.Domain;
using FreteHub.Alocacao.Domain.Score;
using FreteHub.Contracts.Eventos.Cargas;
using FreteHub.Contracts.Eventos.Frota;

namespace FreteHub.Testes.Unidade.Alocacao;

/// <summary>Veículos, candidatos e cargas válidos. Cada teste informa só o que importa para ele.</summary>
public static class Exemplos
{
    public static readonly DateTimeOffset Agora = new(2027, 1, 10, 12, 0, 0, TimeSpan.Zero);

    public static Veiculo Veiculo(
        decimal pesoKg = 10_000,
        decimal volumeM3 = 50,
        TipoDeVeiculo tipo = TipoDeVeiculo.Sider,
        bool ativo = true,
        double latitude = -23.55,
        Guid? id = null) =>
        FreteHub.Alocacao.Domain.Veiculo.De(new RetratoDoVeiculo(id ?? Guid.NewGuid(), 1, tipo, pesoKg, volumeM3, latitude, -55.72, ativo));

    public static Candidato Candidato(
        decimal pesoKg = 10_000,
        decimal volumeM3 = 50,
        double latitude = -23.55,
        Medida? reservado = null,
        Guid? id = null) =>
        new(id ?? Guid.NewGuid(), new Medida(pesoKg, volumeM3), reservado ?? Medida.Zero, new Coordenada(latitude, -55.72));

    public static Carga Carga(decimal pesoKg = 1_000, decimal volumeM3 = 5, TipoDeCarga tipo = TipoDeCarga.Seca) =>
        FreteHub.Alocacao.Domain.Carga.De(new RetratoDaCarga(Guid.NewGuid(), tipo, pesoKg, volumeM3, -12.54, -55.72));
}
