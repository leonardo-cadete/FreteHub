using FreteHub.Alocacao.Domain;
using FreteHub.Alocacao.Domain.Score;
using FreteHub.Contracts.Comum.Erros;

namespace FreteHub.Testes.Unidade.Alocacao;

/// <summary>
/// Dublê das leituras. Aplica os filtros verdadeiros, em memória, e anota como foi usado,
/// para que o teste confira se tudo foi lido no mesmo instante.
/// </summary>
public sealed class LeituraParaRecomendacaoEmMemoria : ILeituraParaRecomendacao
{
    private bool _instanteFixado;

    public List<Carga> Cargas { get; init; } = [];
    public List<Veiculo> Veiculos { get; init; } = [];
    public int InstantesFixados { get; private set; }
    public bool LeuForaDoInstante { get; private set; }

    public Task<IAsyncDisposable> FixarInstanteAsync(CancellationToken cancellationToken)
    {
        InstantesFixados++;
        _instanteFixado = true;

        return Task.FromResult<IAsyncDisposable>(new Instante(this));
    }

    public Task<Carga> ObterCargaAsync(Guid id, CancellationToken cancellationToken)
    {
        AnotarLeitura();

        return Task.FromResult(Cargas.SingleOrDefault(carga => carga.Id == id) ?? throw new RecursoNaoEncontradoException("Carga", id));
    }

    public Task<int> ContarVeiculosAsync(IEnumerable<FiltroEliminatorio> filtros, CancellationToken cancellationToken) =>
        Task.FromResult(Filtrar(filtros).Count());

    public IAsyncEnumerable<Candidato> LerCandidatos(IEnumerable<FiltroEliminatorio> filtros) =>
        Filtrar(filtros)
            .Select(veiculo => new Candidato(veiculo.Id, veiculo.Capacidade, veiculo.Reservado, veiculo.Posicao))
            .ToAsyncEnumerable();

    // Só executa quando alguém percorre o resultado, como no banco.
    private IEnumerable<Veiculo> Filtrar(IEnumerable<FiltroEliminatorio> filtros)
    {
        AnotarLeitura();

        foreach (var veiculo in Veiculos.Where(veiculo => filtros.All(filtro => filtro.Aprova(veiculo))))
        {
            yield return veiculo;
        }
    }

    private void AnotarLeitura() => LeuForaDoInstante |= !_instanteFixado;

    private sealed class Instante(LeituraParaRecomendacaoEmMemoria leitura) : IAsyncDisposable
    {
        public ValueTask DisposeAsync()
        {
            leitura._instanteFixado = false;
            return ValueTask.CompletedTask;
        }
    }
}
