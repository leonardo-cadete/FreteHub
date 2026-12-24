using FreteHub.Contracts.Comum.Erros;

namespace FreteHub.Cargas.Domain;

public sealed record Peso
{
    public Peso(decimal kg)
    {
        if (kg <= 0)
        {
            throw new RegraDeNegocioException("O peso deve ser maior que zero.");
        }

        Kg = kg;
    }

    public decimal Kg { get; }
}
