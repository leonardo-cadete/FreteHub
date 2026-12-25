using FreteHub.Alocacao.Domain;

namespace FreteHub.Testes.Unidade.Alocacao;

public sealed class TransacaoEmMemoria : ITransacao
{
    public bool Confirmada { get; private set; }

    public Task ConfirmarAsync(CancellationToken cancellationToken)
    {
        Confirmada = true;
        return Task.CompletedTask;
    }

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;
}
