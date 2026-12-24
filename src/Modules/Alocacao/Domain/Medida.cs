namespace FreteHub.Alocacao.Domain;

/// <summary>Peso e volume, que nesta parte do sistema sempre andam juntos: uma carga só cabe se couber nos dois.</summary>
public sealed record Medida(decimal PesoKg, decimal VolumeM3);
