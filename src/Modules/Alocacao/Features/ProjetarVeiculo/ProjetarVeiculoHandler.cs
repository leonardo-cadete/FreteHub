using FreteHub.Alocacao.Domain;
using FreteHub.Alocacao.Infra;
using FreteHub.Contracts.Eventos.Frota;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace FreteHub.Alocacao.Features.ProjetarVeiculo;

/// <summary>
/// Mantém a cópia local do veículo. Os três eventos trazem o retrato completo,
/// então o tratamento é o mesmo, inclusive se a alteração chegar antes do cadastro.
/// </summary>
public sealed class ProjetarVeiculoHandler(AlocacaoDbContext contexto) :
    INotificationHandler<VeiculoCadastrado>,
    INotificationHandler<VeiculoAlterado>,
    INotificationHandler<VeiculoInativado>
{
    public ValueTask Handle(VeiculoCadastrado evento, CancellationToken cancellationToken) =>
        ProjetarAsync(evento.Veiculo, cancellationToken);

    public ValueTask Handle(VeiculoAlterado evento, CancellationToken cancellationToken) =>
        ProjetarAsync(evento.Veiculo, cancellationToken);

    public ValueTask Handle(VeiculoInativado evento, CancellationToken cancellationToken) =>
        ProjetarAsync(evento.Veiculo, cancellationToken);

    private async ValueTask ProjetarAsync(RetratoDoVeiculo retrato, CancellationToken cancellationToken)
    {
        var veiculo = await contexto.Veiculos.SingleOrDefaultAsync(v => v.Id == retrato.VeiculoId, cancellationToken);

        if (veiculo is null)
        {
            contexto.Veiculos.Add(Veiculo.De(retrato));
        }
        else
        {
            veiculo.Atualizar(retrato);
        }

        await contexto.SaveChangesAsync(cancellationToken);
    }
}
