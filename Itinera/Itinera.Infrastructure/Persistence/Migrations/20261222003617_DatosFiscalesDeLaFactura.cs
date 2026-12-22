using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Itinera.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class DatosFiscalesDeLaFactura : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CategoriaIvaReceptor",
                table: "Facturas",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CondicionIvaEmisor",
                table: "Facturas",
                type: "character varying(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DocumentoReceptor",
                table: "Facturas",
                type: "character varying(11)",
                maxLength: 11,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TipoDocumentoReceptor",
                table: "Facturas",
                type: "integer",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CategoriaIvaReceptor",
                table: "Facturas");

            migrationBuilder.DropColumn(
                name: "CondicionIvaEmisor",
                table: "Facturas");

            migrationBuilder.DropColumn(
                name: "DocumentoReceptor",
                table: "Facturas");

            migrationBuilder.DropColumn(
                name: "TipoDocumentoReceptor",
                table: "Facturas");
        }
    }
}
