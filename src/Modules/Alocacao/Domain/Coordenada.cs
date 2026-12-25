namespace FreteHub.Alocacao.Domain;

public sealed record Coordenada(double Latitude, double Longitude)
{
    private const double RaioDaTerraEmKm = 6371;

    /// <summary>Distância em linha reta sobre a superfície da Terra (fórmula de Haversine).</summary>
    public double DistanciaEmKmAte(Coordenada outra)
    {
        var senoDaLatitude = Math.Sin(double.DegreesToRadians(outra.Latitude - Latitude) / 2);
        var senoDaLongitude = Math.Sin(double.DegreesToRadians(outra.Longitude - Longitude) / 2);

        var a = senoDaLatitude * senoDaLatitude
            + Math.Cos(double.DegreesToRadians(Latitude)) * Math.Cos(double.DegreesToRadians(outra.Latitude))
            * senoDaLongitude * senoDaLongitude;

        // Em pontos opostos do globo, o arredondamento pode passar de 1 e a raiz deixaria de existir.
        return 2 * RaioDaTerraEmKm * Math.Asin(Math.Sqrt(Math.Min(a, 1)));
    }
}
