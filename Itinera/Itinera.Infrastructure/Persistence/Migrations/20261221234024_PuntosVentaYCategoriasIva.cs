using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Itinera.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class PuntosVentaYCategoriasIva : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CategoriasIva",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CodigoArca = table.Column<int>(type: "integer", nullable: false),
                    Nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Abreviatura = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    LetraComprobante = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: false),
                    EmpresaId = table.Column<int>(type: "integer", nullable: false),
                    Activo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CategoriasIva", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CategoriasIva_Empresas_EmpresaId",
                        column: x => x.EmpresaId,
                        principalTable: "Empresas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PuntosVenta",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Numero = table.Column<int>(type: "integer", nullable: false),
                    Sistema = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Domicilio = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    NombreFantasia = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    Actividad = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    EmpresaId = table.Column<int>(type: "integer", nullable: false),
                    Activo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PuntosVenta", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PuntosVenta_Empresas_EmpresaId",
                        column: x => x.EmpresaId,
                        principalTable: "Empresas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CategoriasIva_EmpresaId_CodigoArca",
                table: "CategoriasIva",
                columns: new[] { "EmpresaId", "CodigoArca" },
                unique: true,
                filter: "\"Activo\"");

            migrationBuilder.CreateIndex(
                name: "IX_PuntosVenta_EmpresaId_Numero",
                table: "PuntosVenta",
                columns: new[] { "EmpresaId", "Numero" },
                unique: true,
                filter: "\"Activo\"");

            // Cada agencia existente arranca con las categorías de IVA de ARCA; las nuevas, al darse de alta.
            migrationBuilder.Sql("""
                INSERT INTO "CategoriasIva" ("EmpresaId", "CodigoArca", "Nombre", "Abreviatura", "LetraComprobante", "Activo")
                SELECT e."Id", c.codigo, c.nombre, c.abreviatura, c.letra, TRUE
                FROM "Empresas" AS e
                CROSS JOIN (VALUES
                    (1, 'Responsable Inscripto', 'R. Insc', 'A'),
                    (4, 'Sujeto Exento', 'Exento', 'B'),
                    (5, 'Consumidor Final', 'C. Final', 'B')
                ) AS c (codigo, nombre, abreviatura, letra);
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CategoriasIva");

            migrationBuilder.DropTable(
                name: "PuntosVenta");
        }
    }
}
