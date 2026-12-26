using FreteHub.Alocacao.Domain;
using FreteHub.Alocacao.Domain.Score;

namespace FreteHub.Alocacao.Features.AlocarAutomaticamente;

/// <param name="Recomendacao">Por que este veículo foi escolhido. Vazio quando a carga já estava alocada: a nota não fica guardada.</param>
public sealed record AlocarAutomaticamenteResponse(
    Guid Id,
    Guid CargaId,
    Guid VeiculoId,
    StatusDaAlocacao Status,
    Recomendacao? Recomendacao);
