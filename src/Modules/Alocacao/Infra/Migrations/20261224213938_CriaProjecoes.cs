using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FreteHub.Alocacao.Infra.Migrations
{
    /// <inheritdoc />
    public partial class CriaProjecoes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "alocacao");

            migrationBuilder.CreateTable(
                name: "cargas",
                schema: "alocacao",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tipo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    encerrada = table.Column<bool>(type: "boolean", nullable: false),
                    peso_kg = table.Column<decimal>(type: "numeric(12,3)", precision: 12, scale: 3, nullable: false),
                    volume_m3 = table.Column<decimal>(type: "numeric(12,3)", precision: 12, scale: 3, nullable: false),
                    origem_latitude = table.Column<double>(type: "double precision", nullable: false),
                    origem_longitude = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_cargas", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "veiculos",
                schema: "alocacao",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    versao = table.Column<int>(type: "integer", nullable: false),
                    tipo = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    ativo = table.Column<bool>(type: "boolean", nullable: false),
                    capacidade_peso_kg = table.Column<decimal>(type: "numeric(12,3)", precision: 12, scale: 3, nullable: false),
                    capacidade_volume_m3 = table.Column<decimal>(type: "numeric(12,3)", precision: 12, scale: 3, nullable: false),
                    latitude = table.Column<double>(type: "double precision", nullable: false),
                    longitude = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_veiculos", x => x.id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "cargas",
                schema: "alocacao");

            migrationBuilder.DropTable(
                name: "veiculos",
                schema: "alocacao");
        }
    }
}
