using System.Data;
using Dapper;

namespace FreteHub.Cargas.Infra;

/// <summary>
/// Ensina o Dapper a ler datas. O Postgres guarda o instante em UTC, e o driver o entrega como <see cref="DateTime"/>,
/// que o Dapper não converte sozinho para <see cref="DateTimeOffset"/>.
/// </summary>
internal sealed class DataEmUtc : SqlMapper.TypeHandler<DateTimeOffset>
{
    public override DateTimeOffset Parse(object valor) => new((DateTime)valor);

    public override void SetValue(IDbDataParameter parametro, DateTimeOffset data) => parametro.Value = data.ToUniversalTime();
}
