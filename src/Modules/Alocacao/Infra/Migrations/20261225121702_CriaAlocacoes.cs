using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace FreteHub.Alocacao.Infra.Migrations
{
    /// <inheritdoc />
    public partial class CriaAlocacoes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "reservado_peso_kg",
                schema: "alocacao",
                table: "veiculos",
                type: "numeric(12,3)",
                precision: 12,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "reservado_volume_m3",
                schema: "alocacao",
                table: "veiculos",
                type: "numeric(12,3)",
                precision: 12,
                scale: 3,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "ultima_alocacao",
                schema: "alocacao",
                table: "cargas",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "alocacoes",
                schema: "alocacao",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    carga_id = table.Column<Guid>(type: "uuid", nullable: false),
                    veiculo_id = table.Column<Guid>(type: "uuid", nullable: false),
                    numero = table.Column<int>(type: "integer", nullable: false),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    criada_em = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    finalizada_em = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    reservado_peso_kg = table.Column<decimal>(type: "numeric(12,3)", precision: 12, scale: 3, nullable: false),
                    reservado_volume_m3 = table.Column<decimal>(type: "numeric(12,3)", precision: 12, scale: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_alocacoes", x => x.id);
                    table.ForeignKey(
                        name: "fk_alocacoes_cargas_carga_id",
                        column: x => x.carga_id,
                        principalSchema: "alocacao",
                        principalTable: "cargas",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_alocacoes_veiculos_veiculo_id",
                        column: x => x.veiculo_id,
                        principalSchema: "alocacao",
                        principalTable: "veiculos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "outbox",
                schema: "alocacao",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    tipo = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    conteudo = table.Column<string>(type: "jsonb", nullable: false),
                    ocorrido_em = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    processado_em = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    tentativas = table.Column<int>(type: "integer", nullable: false),
                    proxima_tentativa_em = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    ultimo_erro = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_outbox", x => x.id);
                });

            migrationBuilder.CreateIndex(
                name: "ix_alocacoes_veiculo_id",
                schema: "alocacao",
                table: "alocacoes",
                column: "veiculo_id");

            migrationBuilder.CreateIndex(
                name: "ux_alocacoes_ativa_por_carga",
                schema: "alocacao",
                table: "alocacoes",
                column: "carga_id",
                unique: true,
                filter: "status = 'Ativa'");

            migrationBuilder.CreateIndex(
                name: "ix_outbox_pendentes",
                schema: "alocacao",
                table: "outbox",
                column: "id",
                filter: "processado_em IS NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "alocacoes",
                schema: "alocacao");

            migrationBuilder.DropTable(
                name: "outbox",
                schema: "alocacao");

            migrationBuilder.DropColumn(
                name: "reservado_peso_kg",
                schema: "alocacao",
                table: "veiculos");

            migrationBuilder.DropColumn(
                name: "reservado_volume_m3",
                schema: "alocacao",
                table: "veiculos");

            migrationBuilder.DropColumn(
                name: "ultima_alocacao",
                schema: "alocacao",
                table: "cargas");
        }
    }
}
