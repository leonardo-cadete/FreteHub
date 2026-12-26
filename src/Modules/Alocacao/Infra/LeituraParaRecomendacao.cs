using System.Data;
using FreteHub.Alocacao.Domain;
using FreteHub.Alocacao.Domain.Score;
using FreteHub.Contracts.Comum.Erros;
using Microsoft.EntityFrameworkCore;

namespace FreteHub.Alocacao.Infra;

internal sealed class LeituraParaRecomendacao(AlocacaoDbContext contexto) : ILeituraParaRecomendacao
{
    public async Task<IAsyncDisposable> FixarInstanteAsync(CancellationToken cancellationToken) =>
        await contexto.Database.BeginTransactionAsync(IsolationLevel.RepeatableRead, cancellationToken);

    public async Task<Carga> ObterCargaAsync(Guid id, CancellationToken cancellationToken) =>
        await contexto.Cargas.AsNoTracking().SingleOrDefaultAsync(carga => carga.Id == id, cancellationToken)
        ?? throw new RecursoNaoEncontradoException("Carga", id);

    public Task<int> ContarVeiculosAsync(IEnumerable<FiltroEliminatorio> filtros, CancellationToken cancellationToken) =>
        Filtrar(filtros).CountAsync(cancellationToken);

    // Campo a campo: com os objetos de valor inteiros, o EF leria todas as colunas do veículo.
    public IAsyncEnumerable<Candidato> LerCandidatos(IEnumerable<FiltroEliminatorio> filtros) =>
        Filtrar(filtros)
            .Select(veiculo => new Candidato(
                veiculo.Id,
                new Medida(veiculo.Capacidade.PesoKg, veiculo.Capacidade.VolumeM3),
                new Medida(veiculo.Reservado.PesoKg, veiculo.Reservado.VolumeM3),
                new Coordenada(veiculo.Posicao.Latitude, veiculo.Posicao.Longitude)))
            .AsAsyncEnumerable();

    // As condições viram SQL: quem elimina os veículos é o banco.
    private IQueryable<Veiculo> Filtrar(IEnumerable<FiltroEliminatorio> filtros) =>
        filtros.Aggregate(contexto.Veiculos.AsNoTracking(), (veiculos, filtro) => veiculos.Where(filtro.Condicao));
}
