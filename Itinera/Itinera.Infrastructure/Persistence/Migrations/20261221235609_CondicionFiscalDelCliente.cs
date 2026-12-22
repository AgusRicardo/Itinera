using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Itinera.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CondicionFiscalDelCliente : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CategoriaIvaId",
                table: "Clientes",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NumeroDocumento",
                table: "Clientes",
                type: "character varying(11)",
                maxLength: 11,
                nullable: true);

            // Responsable Inscripto y Exento piden CUIT (2); Consumidor Final, DNI (1).
            migrationBuilder.AddColumn<int>(
                name: "TipoDocumento",
                table: "CategoriasIva",
                type: "integer",
                nullable: false,
                defaultValue: 2);

            migrationBuilder.Sql("""UPDATE "CategoriasIva" SET "TipoDocumento" = 1 WHERE "CodigoArca" = 5;""");

            migrationBuilder.AlterColumn<int>(
                name: "TipoDocumento",
                table: "CategoriasIva",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldDefaultValue: 2);

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_CategoriaIvaId",
                table: "Clientes",
                column: "CategoriaIvaId");

            migrationBuilder.AddForeignKey(
                name: "FK_Clientes_CategoriasIva_CategoriaIvaId",
                table: "Clientes",
                column: "CategoriaIvaId",
                principalTable: "CategoriasIva",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Clientes_CategoriasIva_CategoriaIvaId",
                table: "Clientes");

            migrationBuilder.DropIndex(
                name: "IX_Clientes_CategoriaIvaId",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "CategoriaIvaId",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "NumeroDocumento",
                table: "Clientes");

            migrationBuilder.DropColumn(
                name: "TipoDocumento",
                table: "CategoriasIva");
        }
    }
}
