using FreteHub.Contracts.Comum.Erros;

namespace FreteHub.Cargas.Domain;

/// <summary>Ponto de coleta ou de entrega. A cidade é o rótulo; quem diz onde fica é a coordenada.</summary>
public sealed record Local
{
    public Local(string cidade, Coordenada coordenada)
    {
        if (string.IsNullOrWhiteSpace(cidade))
        {
            throw new RegraDeNegocioException("A cidade é obrigatória.");
        }

        Cidade = cidade.Trim();
        Coordenada = coordenada;
    }

    // O EF Core não sabe passar um value object para o construtor de outro.
    private Local()
    {
    }

    public string Cidade { get; } = "";
    public Coordenada Coordenada { get; } = null!;
}
