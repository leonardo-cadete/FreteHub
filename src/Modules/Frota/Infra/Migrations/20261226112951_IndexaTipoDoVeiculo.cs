using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FreteHub.Frota.Infra.Migrations
{
    /// <inheritdoc />
    public partial class IndexaTipoDoVeiculo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "ix_veiculos_tipo_placa",
                schema: "frota",
                table: "veiculos",
                columns: new[] { "tipo", "placa" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_veiculos_tipo_placa",
                schema: "frota",
                table: "veiculos");
        }
    }
}
