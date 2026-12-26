namespace FreteHub.Contracts.Eventos.Cargas;

// Começa em 1 para que um tipo não informado seja inválido, e não uma carga seca.
// Potências de dois: o .NET lê "Seca, Granel" como a soma dos dois valores, e assim a soma nunca é um valor válido.
public enum TipoDeCarga
{
    Seca = 1,
    Granel = 2,
    Refrigerada = 4
}
