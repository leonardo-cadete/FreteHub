using FreteHub.Contracts.Comum.Erros;

namespace FreteHub.Cargas.Domain;

public sealed record Volume
{
    public Volume(decimal m3)
    {
        if (m3 <= 0)
        {
            throw new RegraDeNegocioException("O volume deve ser maior que zero.");
        }

        M3 = m3;
    }

    public decimal M3 { get; }
}
