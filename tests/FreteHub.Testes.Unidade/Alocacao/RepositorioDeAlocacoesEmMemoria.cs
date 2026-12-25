using FreteHub.Alocacao.Domain;
using FreteHub.Contracts.Comum.Erros;
using FreteHub.Contracts.Eventos;
using FreteHub.Contracts.Eventos.Cargas;
using Reserva = FreteHub.Alocacao.Domain.Alocacao;

namespace FreteHub.Testes.Unidade.Alocacao;

/// <summary>Dublê do repositório. Guarda a transação e os eventos para que o teste confira o que foi confirmado.</summary>
public sealed class RepositorioDeAlocacoesEmMemoria : IRepositorioDeAlocacoes
{
    public List<Carga> Cargas { get; init; } = [];
    public List<Veiculo> Veiculos { get; init; } = [];
    public List<Reserva> Alocacoes { get; init; } = [];
    public List<IEventoDeIntegracao> Eventos { get; } = [];
    public TransacaoEmMemoria? UltimaTransacao { get; private set; }

    public Task<ITransacao> IniciarTransacaoAsync(CancellationToken cancellationToken) =>
        Task.FromResult<ITransacao>(UltimaTransacao = new TransacaoEmMemoria());

    public Task<Carga> BloquearCargaAsync(Guid id, CancellationToken cancellationToken) =>
        Task.FromResult(Cargas.SingleOrDefault(carga => carga.Id == id) ?? throw new RecursoNaoEncontradoException("Carga", id));

    public Task<Carga> BloquearOuRegistrarCargaAsync(RetratoDaCarga retrato, CancellationToken cancellationToken)
    {
        var carga = Cargas.SingleOrDefault(c => c.Id == retrato.CargaId);
        if (carga is null)
        {
            Cargas.Add(carga = Carga.De(retrato));
        }

        return Task.FromResult(carga);
    }

    public Task<Reserva> BloquearCargaDaAlocacaoAsync(Guid alocacaoId, CancellationToken cancellationToken) =>
        Task.FromResult(Alocacoes.SingleOrDefault(alocacao => alocacao.Id == alocacaoId) ?? throw new RecursoNaoEncontradoException("Alocação", alocacaoId));

    public Task<Reserva?> ObterAtivaDaCargaAsync(Guid cargaId, CancellationToken cancellationToken) =>
        Task.FromResult(Alocacoes.SingleOrDefault(alocacao => alocacao.CargaId == cargaId && alocacao.Status == StatusDaAlocacao.Ativa));

    public Task<Veiculo> BloquearVeiculoAsync(Guid id, CancellationToken cancellationToken) =>
        Task.FromResult(Veiculos.SingleOrDefault(veiculo => veiculo.Id == id) ?? throw new RecursoNaoEncontradoException("Veículo", id));

    public void Adicionar(Reserva alocacao) => Alocacoes.Add(alocacao);

    public void Publicar(IEventoDeIntegracao evento) => Eventos.Add(evento);
}
