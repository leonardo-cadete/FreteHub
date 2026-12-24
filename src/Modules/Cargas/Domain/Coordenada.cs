using FreteHub.Contracts.Comum.Erros;

namespace FreteHub.Cargas.Domain;

public sealed record Coordenada
{
    public Coordenada(double latitude, double longitude)
    {
        // Escrito pelo que é aceito, e não pelo que é recusado, para que NaN também caia fora.
        if (latitude is not (>= -90 and <= 90))
        {
            throw new RegraDeNegocioException("A latitude deve estar entre -90 e 90.");
        }

        if (longitude is not (>= -180 and <= 180))
        {
            throw new RegraDeNegocioException("A longitude deve estar entre -180 e 180.");
        }

        Latitude = latitude;
        Longitude = longitude;
    }

    public double Latitude { get; }
    public double Longitude { get; }
}
