using FreteHub.Contracts.Comum;
using FreteHub.Frota.Domain;
using FreteHub.Frota.Infra;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace FreteHub.Frota.Features.ListarVeiculos;

public sealed class ListarVeiculosHandler(FrotaDbContext frota)
    : IQueryHandler<ListarVeiculosQuery, ResultadoPaginado<VeiculoListado>>
{
    public async ValueTask<ResultadoPaginado<VeiculoListado>> Handle(ListarVeiculosQuery consulta, CancellationToken cancellationToken)
    {
        var filtro = consulta.Filtro;
        var veiculos = Filtrar(consulta);

        var total = await veiculos.CountAsync(cancellationToken);
        var itens = await veiculos
            .OrderBy(veiculo => veiculo.Placa)
            .Skip((filtro.Pagina - 1) * filtro.TamanhoPagina)
            .Take(filtro.TamanhoPagina)
            .Select(veiculo => new VeiculoListado(
                veiculo.Id,
                veiculo.TransportadoraId,
                veiculo.Placa,
                veiculo.Tipo,
                veiculo.CapacidadePesoKg,
                veiculo.CapacidadeVolumeM3,
                veiculo.Status))
            .ToListAsync(cancellationToken);

        return new ResultadoPaginado<VeiculoListado>(itens, filtro.Pagina, filtro.TamanhoPagina, total);
    }

    // Cada filtro só entra no SQL quando informado, para que o banco possa usar o índice adequado.
    private IQueryable<Veiculo> Filtrar(ListarVeiculosQuery consulta)
    {
        var veiculos = frota.Veiculos.AsNoTracking();

        if (consulta.RestritoAoDono is { } dono)
        {
            veiculos = veiculos.Where(veiculo => veiculo.TransportadoraId == dono);
        }

        if (consulta.Filtro.TransportadoraId is { } transportadoraId)
        {
            veiculos = veiculos.Where(veiculo => veiculo.TransportadoraId == transportadoraId);
        }

        if (consulta.Filtro.Tipo is { } tipo)
        {
            veiculos = veiculos.Where(veiculo => veiculo.Tipo == tipo);
        }

        if (consulta.Filtro.Status is { } status)
        {
            veiculos = veiculos.Where(veiculo => veiculo.Status == status);
        }

        return veiculos;
    }
}
