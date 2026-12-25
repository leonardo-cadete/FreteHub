namespace FreteHub.Alocacao.Domain;

/// <summary>Sustenta os bloqueios até o fim da operação. Se for descartada sem confirmar, nada é gravado.</summary>
public interface ITransacao : IAsyncDisposable
{
    Task ConfirmarAsync(CancellationToken cancellationToken);
}
