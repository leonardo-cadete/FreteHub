namespace FreteHub.Alocacao.Domain;

/// <summary>Peso e volume, que nesta parte do sistema sempre andam juntos: uma carga só cabe se couber nos dois.</summary>
public sealed record Medida(decimal PesoKg, decimal VolumeM3)
{
    public static readonly Medida Zero = new(0, 0);

    public static Medida operator +(Medida a, Medida b) => new(a.PesoKg + b.PesoKg, a.VolumeM3 + b.VolumeM3);

    public static Medida operator -(Medida a, Medida b) => new(a.PesoKg - b.PesoKg, a.VolumeM3 - b.VolumeM3);
}
