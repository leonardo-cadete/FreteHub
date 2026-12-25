using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FreteHub.Alocacao.Infra.Migrations
{
    /// <inheritdoc />
    public partial class IndexaCapacidadeLivre : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Atende os filtros eliminatórios da recomendação. É SQL porque o EF não indexa colunas de objetos de valor.
            migrationBuilder.Sql(
                """
                CREATE INDEX ix_veiculos_capacidade_livre ON alocacao.veiculos (
                    tipo,
                    (capacidade_peso_kg - reservado_peso_kg),
                    (capacidade_volume_m3 - reservado_volume_m3))
                WHERE ativo
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP INDEX alocacao.ix_veiculos_capacidade_livre");
        }
    }
}
