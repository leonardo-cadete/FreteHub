using Dapper;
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
        var condicoes = Condicoes(consulta);

        // Dois comandos em uma só ida ao banco. As colunas seguem a ordem e os nomes de CargaListada.
        var comando = new CommandDefinition(
            $"""
            SELECT count(*) FROM cargas.cargas {condicoes};

            SELECT id,
                   embarcador_id AS EmbarcadorId,
                   criada_em AS CriadaEm,
                   origem_cidade AS CidadeDeOrigem,
                   destino_cidade AS CidadeDeDestino,
                   peso_kg AS PesoKg,
                   volume_m3 AS VolumeM3,
                   tipo,
                   status
            FROM cargas.cargas {condicoes}
            ORDER BY criada_em DESC, id DESC
            LIMIT @Limite OFFSET @Deslocamento
            """,
            new
            {
                Dono = consulta.RestritoAoDono,
                filtro.EmbarcadorId,
                // O banco guarda o nome, e o Dapper enviaria o número.
                Status = filtro.Status?.ToString(),
                De = filtro.De?.ToUniversalTime(),
                Ate = filtro.Ate?.ToUniversalTime(),
                Limite = filtro.TamanhoPagina,
                Deslocamento = (filtro.Pagina - 1) * filtro.TamanhoPagina
            },
            cancellationToken: cancellationToken);

        await using var leitura = await contexto.Database.GetDbConnection().QueryMultipleAsync(comando);
        var total = await leitura.ReadSingleAsync<int>();
        var itens = await leitura.ReadAsync<CargaListada>();

        return new ResultadoPaginado<CargaListada>(itens.AsList(), filtro.Pagina, filtro.TamanhoPagina, total);
    }

    // Cada filtro só entra no SQL quando informado, para que o banco possa usar o índice adequado.
    // São textos fixos: o que o usuário informa vai sempre por parâmetro.
    private static string Condicoes(ListarCargasQuery consulta)
    {
        var condicoes = new List<string>();

        if (consulta.RestritoAoDono is not null)
        {
            condicoes.Add("embarcador_id = @Dono");
        }

        if (consulta.Filtro.EmbarcadorId is not null)
        {
            condicoes.Add("embarcador_id = @EmbarcadorId");
        }

        if (consulta.Filtro.Status is not null)
        {
            condicoes.Add("status = @Status");
        }

        if (consulta.Filtro.De is not null)
        {
            condicoes.Add("criada_em >= @De");
        }

        if (consulta.Filtro.Ate is not null)
        {
            condicoes.Add("criada_em <= @Ate");
        }

        return condicoes.Count == 0 ? "" : $"WHERE {string.Join(" AND ", condicoes)}";
    }
}
