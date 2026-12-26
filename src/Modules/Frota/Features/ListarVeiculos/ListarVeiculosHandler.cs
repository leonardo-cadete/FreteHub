using Dapper;
using FreteHub.Contracts.Comum;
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
        var condicoes = Condicoes(consulta);

        // Dois comandos em uma só ida ao banco. As colunas seguem a ordem e os nomes de VeiculoListado.
        var comando = new CommandDefinition(
            $"""
            SELECT count(*) FROM frota.veiculos {condicoes};

            SELECT id,
                   transportadora_id AS TransportadoraId,
                   placa,
                   tipo,
                   capacidade_peso_kg AS CapacidadePesoKg,
                   capacidade_volume_m3 AS CapacidadeVolumeM3,
                   status
            FROM frota.veiculos {condicoes}
            ORDER BY placa
            LIMIT @Limite OFFSET @Deslocamento
            """,
            new
            {
                Dono = consulta.RestritoAoDono,
                filtro.TransportadoraId,
                // O banco guarda o nome, e o Dapper enviaria o número.
                Tipo = filtro.Tipo?.ToString(),
                Status = filtro.Status?.ToString(),
                Limite = filtro.TamanhoPagina,
                Deslocamento = (filtro.Pagina - 1) * filtro.TamanhoPagina
            },
            cancellationToken: cancellationToken);

        await using var leitura = await frota.Database.GetDbConnection().QueryMultipleAsync(comando);
        var total = await leitura.ReadSingleAsync<int>();
        var itens = await leitura.ReadAsync<VeiculoListado>();

        return new ResultadoPaginado<VeiculoListado>(itens.AsList(), filtro.Pagina, filtro.TamanhoPagina, total);
    }

    // Cada filtro só entra no SQL quando informado, para que o banco possa usar o índice adequado.
    // São textos fixos: o que o usuário informa vai sempre por parâmetro.
    private static string Condicoes(ListarVeiculosQuery consulta)
    {
        var condicoes = new List<string>();

        if (consulta.RestritoAoDono is not null)
        {
            condicoes.Add("transportadora_id = @Dono");
        }

        if (consulta.Filtro.TransportadoraId is not null)
        {
            condicoes.Add("transportadora_id = @TransportadoraId");
        }

        if (consulta.Filtro.Tipo is not null)
        {
            condicoes.Add("tipo = @Tipo");
        }

        if (consulta.Filtro.Status is not null)
        {
            condicoes.Add("status = @Status");
        }

        return condicoes.Count == 0 ? "" : $"WHERE {string.Join(" AND ", condicoes)}";
    }
}
