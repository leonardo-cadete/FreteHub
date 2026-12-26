namespace FreteHub.Contracts.Eventos.Frota;

// Começa em 1 para que um tipo não informado seja inválido, e não um baú.
// Potências de dois: o .NET lê "Bau, Sider" como a soma dos dois valores, e assim a soma nunca é um valor válido.
public enum TipoDeVeiculo
{
    Bau = 1,
    Sider = 2,
    Graneleiro = 4,
    Refrigerado = 8
}
