using FreteHub.Cargas.Domain;
using FreteHub.Cargas.Infra;
using FreteHub.Contracts.Comum;
using Mediator;
using Microsoft.EntityFrameworkCore;

namespace FreteHub.Cargas.Features.ListarCargas;

public sealed class ListarCargasHandler(CargasDbContext contexto)
    : IQueryHandler<ListarCargasQuery, ResultadoPaginado<CargaListada>>
{
    public async ValueTask<ResultadoPaginado<CargaListada>> Handle(ListarCargasQuery consulta, CancellationToken cancellationToken)
    {
        var filtro = consulta.Filtro;
        var cargas = Filtrar(consulta);

        var total = await cargas.CountAsync(cancellationToken);
        var itens = await cargas
            .OrderByDescending(carga => carga.CriadaEm)
            .ThenByDescending(carga => carga.Id)
            .Skip((filtro.Pagina - 1) * filtro.TamanhoPagina)
            .Take(filtro.TamanhoPagina)
            .Select(carga => new CargaListada(
                carga.Id,
                carga.EmbarcadorId,
                carga.CriadaEm,
                carga.Origem.Cidade,
                carga.Destino.Cidade,
                carga.Peso.Kg,
                carga.Volume.M3,
                carga.Tipo,
                carga.Status))
            .ToListAsync(cancellationToken);

        return new ResultadoPaginado<CargaListada>(itens, filtro.Pagina, filtro.TamanhoPagina, total);
    }

    // Cada filtro só entra no SQL quando informado, para que o banco possa usar o índice adequado.
    private IQueryable<Carga> Filtrar(ListarCargasQuery consulta)
    {
        var cargas = contexto.Cargas.AsNoTracking();

        if (consulta.RestritoAoDono is { } dono)
        {
            cargas = cargas.Where(carga => carga.EmbarcadorId == dono);
        }

        if (consulta.Filtro.EmbarcadorId is { } embarcadorId)
        {
            cargas = cargas.Where(carga => carga.EmbarcadorId == embarcadorId);
        }

        if (consulta.Filtro.Status is { } status)
        {
            cargas = cargas.Where(carga => carga.Status == status);
        }

        if (consulta.Filtro.De?.ToUniversalTime() is { } de)
        {
            cargas = cargas.Where(carga => carga.CriadaEm >= de);
        }

        if (consulta.Filtro.Ate?.ToUniversalTime() is { } ate)
        {
            cargas = cargas.Where(carga => carga.CriadaEm <= ate);
        }

        return cargas;
    }
}
