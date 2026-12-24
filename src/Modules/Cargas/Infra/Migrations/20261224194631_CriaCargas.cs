using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace FreteHub.Cargas.Infra.Migrations
{
    /// <inheritdoc />
    public partial class CriaCargas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "cargas");

            migrationBuilder.CreateTable(
                name: "cargas",
                schema: "cargas",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    embarcador_id = table.Column<Guid>(type: "uuid", nullable: false),
                    criada_em = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    chave_de_idempotencia = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    resumo_do_pedido = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    tipo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    alocacao_id = table.Column<Guid>(type: "uuid", nullable: true),
                    ultima_alocacao = table.Column<int>(type: "integer", nullable: false),
                    xmin = table.Column<uint>(type: "xid", rowVersion: true, nullable: false),
                    destino_cidade = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    destino_latitude = table.Column<double>(type: "double precision", nullable: false),
                    destino_longitude = table.Column<double>(type: "double precision", nullable: false),
                    janela_fim = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    janela_inicio = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    origem_cidade = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    origem_latitude = table.Column<double>(type: "double precision", nullable: false),
                    origem_longitude = table.Column<double>(type: "double precision", nullable: false),
                    peso_kg = table.Column<decimal>(type: "numeric(12,3)", precision: 12, scale: 3, nullable: false),
                    volume_m3 = table.Column<decimal>(type: "numeric(12,3)", precision: 12, scale: 3, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_cargas", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "outbox",
                schema: "cargas",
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
                name: "ix_cargas_criada_em_id",
                schema: "cargas",
                table: "cargas",
                columns: new[] { "criada_em", "id" });

            migrationBuilder.CreateIndex(
                name: "ix_cargas_embarcador_id_criada_em_id",
                schema: "cargas",
                table: "cargas",
                columns: new[] { "embarcador_id", "criada_em", "id" });

            migrationBuilder.CreateIndex(
                name: "ix_cargas_status_criada_em_id",
                schema: "cargas",
                table: "cargas",
                columns: new[] { "status", "criada_em", "id" });

            migrationBuilder.CreateIndex(
                name: "ux_cargas_chave_de_idempotencia",
                schema: "cargas",
                table: "cargas",
                columns: new[] { "embarcador_id", "chave_de_idempotencia" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_outbox_pendentes",
                schema: "cargas",
                table: "outbox",
                column: "id",
                filter: "processado_em IS NULL");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "cargas",
                schema: "cargas");

            migrationBuilder.DropTable(
                name: "outbox",
                schema: "cargas");
        }
    }
}
