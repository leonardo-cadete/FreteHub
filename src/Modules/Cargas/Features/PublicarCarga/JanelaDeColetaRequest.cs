namespace FreteHub.Cargas.Features.PublicarCarga;

/// <summary>Horários em UTC. Um fuso informado é convertido.</summary>
public sealed record JanelaDeColetaRequest(DateTimeOffset? Inicio, DateTimeOffset? Fim);
