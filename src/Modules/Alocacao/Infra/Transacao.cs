using FreteHub.Alocacao.Domain;
using Microsoft.EntityFrameworkCore.Storage;

namespace FreteHub.Alocacao.Infra;

internal sealed class Transacao(AlocacaoDbContext contexto, IDbContextTransaction transacao) : ITransacao
{
    public async Task ConfirmarAsync(CancellationToken cancellationToken)
    {
        await contexto.SaveChangesAsync(cancellationToken);
        await transacao.CommitAsync(cancellationToken);
    }

    public ValueTask DisposeAsync() => transacao.DisposeAsync();
}
