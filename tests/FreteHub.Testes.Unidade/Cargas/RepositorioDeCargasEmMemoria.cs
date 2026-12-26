using FreteHub.Cargas.Domain;
using FreteHub.Contracts.Comum.Erros;
using FreteHub.Contracts.Eventos;

namespace FreteHub.Testes.Unidade.Cargas;

/// <summary>Dublê do repositório. Guarda os eventos para que o teste confira o que foi anunciado.</summary>
public sealed class RepositorioDeCargasEmMemoria(params Carga[] cargas) : IRepositorioDeCargas
{
    private readonly List<Carga> _cargas = [.. cargas];

    public List<IEventoDeIntegracao> Eventos { get; } = [];

    /// <summary>Carga que outra requisição grava entre a consulta da chave e a gravação desta.</summary>
    public Carga? GravadaPorOutraRequisicao { get; init; }

    public Task<Carga> AlterarAsync(
        Guid id,
        Guid embarcadorId,
        Func<Carga, IEventoDeIntegracao?> alterar,
        CancellationToken cancellationToken)
    {
        var carga = _cargas.SingleOrDefault(carga => carga.Id == id && carga.EmbarcadorId == embarcadorId)
            ?? throw new RecursoNaoEncontradoException("Carga", id);

        if (alterar(carga) is { } evento)
        {
            Eventos.Add(evento);
        }

        return Task.FromResult(carga);
    }

    public Task<Carga?> ObterPelaChaveAsync(Guid embarcadorId, string chaveDeIdempotencia, CancellationToken cancellationToken) =>
        Task.FromResult(_cargas.SingleOrDefault(carga =>
            carga.EmbarcadorId == embarcadorId && carga.ChaveDeIdempotencia == chaveDeIdempotencia));

    public Task<Carga> AdicionarAsync(Carga carga, IEventoDeIntegracao evento, CancellationToken cancellationToken)
    {
        if (GravadaPorOutraRequisicao is not null)
        {
            return Task.FromResult(GravadaPorOutraRequisicao);
        }

        _cargas.Add(carga);
        Eventos.Add(evento);
        return Task.FromResult(carga);
    }
}
