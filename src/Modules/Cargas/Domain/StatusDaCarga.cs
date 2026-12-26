namespace FreteHub.Cargas.Domain;

// Potências de dois: o .NET lê "Publicada, Alocada" como a soma dos dois valores, e assim a soma nunca é um valor válido.
public enum StatusDaCarga
{
    Publicada = 1,
    Alocada = 2,
    Entregue = 4,
    Cancelada = 8
}
