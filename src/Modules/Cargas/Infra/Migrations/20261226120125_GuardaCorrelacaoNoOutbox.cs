using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FreteHub.Cargas.Infra.Migrations
{
    /// <inheritdoc />
    public partial class GuardaCorrelacaoNoOutbox : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "correlacao_id",
                schema: "cargas",
                table: "outbox",
                type: "character varying(64)",
                maxLength: 64,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "correlacao_id",
                schema: "cargas",
                table: "outbox");
        }
    }
}
