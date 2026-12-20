using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Itinera.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CotizacionYDesgloseDeFactura : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "CotizacionAplicada",
                table: "Pagos",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "ImporteRecibido",
                table: "Pagos",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "Moneda",
                table: "Pagos",
                type: "integer",
                nullable: false,
                defaultValue: 1);

            // Los pagos anteriores se hicieron en dólares: lo recibido es lo que se descontó del saldo.
            migrationBuilder.Sql("""UPDATE "Pagos" SET "ImporteRecibido" = "Importe";""");

            migrationBuilder.AddColumn<decimal>(
                name: "CotizacionEmision",
                table: "Facturas",
                type: "numeric(18,2)",
                precision: 18,
                scale: 2,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Grupo",
                table: "DetallesFactura",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Orden",
                table: "DetallesFactura",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Cotizaciones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EmpresaId = table.Column<int>(type: "integer", nullable: false),
                    Fecha = table.Column<DateOnly>(type: "date", nullable: false),
                    Valor = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cotizaciones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Cotizaciones_Empresas_EmpresaId",
                        column: x => x.EmpresaId,
                        principalTable: "Empresas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Cotizaciones_EmpresaId_Fecha",
                table: "Cotizaciones",
                columns: new[] { "EmpresaId", "Fecha" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Cotizaciones");

            migrationBuilder.DropColumn(
                name: "CotizacionAplicada",
                table: "Pagos");

            migrationBuilder.DropColumn(
                name: "ImporteRecibido",
                table: "Pagos");

            migrationBuilder.DropColumn(
                name: "Moneda",
                table: "Pagos");

            migrationBuilder.DropColumn(
                name: "CotizacionEmision",
                table: "Facturas");

            migrationBuilder.DropColumn(
                name: "Grupo",
                table: "DetallesFactura");

            migrationBuilder.DropColumn(
                name: "Orden",
                table: "DetallesFactura");
        }
    }
}
