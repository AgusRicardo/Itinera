using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Itinera.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class LetraYPuntoDeVentaEnFacturas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Letra",
                table: "Facturas",
                type: "character varying(1)",
                maxLength: 1,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NumeroComprobante",
                table: "Facturas",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PuntoVentaId",
                table: "Facturas",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CondicionIva",
                table: "Empresas",
                type: "character varying(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "IVA RESPONSABLE INSCRITO");

            migrationBuilder.CreateIndex(
                name: "IX_Facturas_EmpresaId_PuntoVentaId_Letra_NumeroComprobante",
                table: "Facturas",
                columns: new[] { "EmpresaId", "PuntoVentaId", "Letra", "NumeroComprobante" },
                unique: true,
                filter: "\"NumeroComprobante\" IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Facturas_PuntoVentaId",
                table: "Facturas",
                column: "PuntoVentaId");

            migrationBuilder.AddForeignKey(
                name: "FK_Facturas_PuntosVenta_PuntoVentaId",
                table: "Facturas",
                column: "PuntoVentaId",
                principalTable: "PuntosVenta",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            // Los clientes cargados antes de pedir la condición frente al IVA quedan como Consumidor Final,
            // con un DNI provisorio (20.000.000 + su número de cliente) que la agencia corrige al editarlos.
            migrationBuilder.Sql("""
                UPDATE "Clientes" AS c
                SET "CategoriaIvaId" = ci."Id",
                    "NumeroDocumento" = (20000000 + c."Id")::text
                FROM (
                    SELECT "ClienteId", min("EmpresaId") AS "EmpresaId"
                    FROM "EmpresaClientes"
                    GROUP BY "ClienteId"
                ) AS ec
                JOIN "CategoriasIva" AS ci
                  ON ci."EmpresaId" = ec."EmpresaId" AND ci."CodigoArca" = 5 AND ci."Activo"
                WHERE ec."ClienteId" = c."Id"
                  AND c."CategoriaIvaId" IS NULL
                  AND NOT EXISTS (
                      SELECT 1 FROM "Clientes" AS otro
                      WHERE otro."NumeroDocumento" = (20000000 + c."Id")::text);
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Facturas_PuntosVenta_PuntoVentaId",
                table: "Facturas");

            migrationBuilder.DropIndex(
                name: "IX_Facturas_EmpresaId_PuntoVentaId_Letra_NumeroComprobante",
                table: "Facturas");

            migrationBuilder.DropIndex(
                name: "IX_Facturas_PuntoVentaId",
                table: "Facturas");

            migrationBuilder.DropColumn(
                name: "Letra",
                table: "Facturas");

            migrationBuilder.DropColumn(
                name: "NumeroComprobante",
                table: "Facturas");

            migrationBuilder.DropColumn(
                name: "PuntoVentaId",
                table: "Facturas");

            migrationBuilder.DropColumn(
                name: "CondicionIva",
                table: "Empresas");
        }
    }
}
