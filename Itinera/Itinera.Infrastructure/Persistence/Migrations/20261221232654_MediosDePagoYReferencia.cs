using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Itinera.Infrastructure.Persistence.Migrations
{
    /// <summary>
    /// El medio de pago pasa a ser un catálogo (Transferencia, Efectivo) y el texto libre que había
    /// queda como referencia del pago. Los pagos viejos que mencionan una transferencia quedan como tal;
    /// el resto, como efectivo.
    /// </summary>
    public partial class MediosDePagoYReferencia : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MediosPago",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Descripcion = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MediosPago", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "MediosPago",
                columns: new[] { "Id", "Descripcion" },
                values: new object[,]
                {
                    { 1, "Transferencia" },
                    { 2, "Efectivo" }
                });

            migrationBuilder.RenameColumn(
                name: "MedioPago",
                table: "Pagos",
                newName: "Referencia");

            migrationBuilder.AlterColumn<string>(
                name: "Referencia",
                table: "Pagos",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(100)",
                oldMaxLength: 100);

            migrationBuilder.AddColumn<int>(
                name: "MedioPagoId",
                table: "Pagos",
                type: "integer",
                nullable: false,
                defaultValue: 2);

            migrationBuilder.Sql("""
                UPDATE "Pagos" SET "MedioPagoId" = 1 WHERE "Referencia" ILIKE '%transf%';
                UPDATE "Pagos" SET "Referencia" = NULL
                WHERE lower(trim("Referencia")) IN ('', 'efectivo', 'transferencia');
                """);

            migrationBuilder.AlterColumn<int>(
                name: "MedioPagoId",
                table: "Pagos",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldDefaultValue: 2);

            migrationBuilder.AddColumn<string>(
                name: "RegistradoPor",
                table: "Pagos",
                type: "character varying(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Pagos_MedioPagoId",
                table: "Pagos",
                column: "MedioPagoId");

            migrationBuilder.AddForeignKey(
                name: "FK_Pagos_MediosPago_MedioPagoId",
                table: "Pagos",
                column: "MedioPagoId",
                principalTable: "MediosPago",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Pagos_MediosPago_MedioPagoId",
                table: "Pagos");

            migrationBuilder.DropIndex(
                name: "IX_Pagos_MedioPagoId",
                table: "Pagos");

            migrationBuilder.DropColumn(
                name: "RegistradoPor",
                table: "Pagos");

            migrationBuilder.Sql("""
                UPDATE "Pagos" AS p
                SET "Referencia" = left(coalesce(m."Descripcion" || ' - ' || p."Referencia", m."Descripcion"), 100)
                FROM "MediosPago" AS m
                WHERE m."Id" = p."MedioPagoId";
                """);

            migrationBuilder.DropColumn(
                name: "MedioPagoId",
                table: "Pagos");

            migrationBuilder.DropTable(
                name: "MediosPago");

            migrationBuilder.AlterColumn<string>(
                name: "Referencia",
                table: "Pagos",
                type: "character varying(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200,
                oldNullable: true);

            migrationBuilder.RenameColumn(
                name: "Referencia",
                table: "Pagos",
                newName: "MedioPago");
        }
    }
}
