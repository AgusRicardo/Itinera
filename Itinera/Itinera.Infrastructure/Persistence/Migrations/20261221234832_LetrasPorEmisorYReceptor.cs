using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Itinera.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class LetrasPorEmisorYReceptor : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ReglasLetraComprobante",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Emisor = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Receptor = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Letra = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: false),
                    EmpresaId = table.Column<int>(type: "integer", nullable: false),
                    Activo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReglasLetraComprobante", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReglasLetraComprobante_Empresas_EmpresaId",
                        column: x => x.EmpresaId,
                        principalTable: "Empresas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ReglasLetraComprobante_EmpresaId_Emisor_Receptor",
                table: "ReglasLetraComprobante",
                columns: new[] { "EmpresaId", "Emisor", "Receptor" },
                unique: true,
                filter: "\"Activo\"");

            // Cada agencia existente arranca con la tabla de letras de ARCA; las nuevas, al darse de alta.
            migrationBuilder.Sql("""
                INSERT INTO "ReglasLetraComprobante" ("EmpresaId", "Emisor", "Receptor", "Letra", "Activo")
                SELECT e."Id", r.emisor, r.receptor, r.letra, TRUE
                FROM "Empresas" AS e
                CROSS JOIN (VALUES
                    ('IVA RESPONSABLE INSCRITO', 'Cliente del Exterior', 'E'),
                    ('IVA RESPONSABLE INSCRITO', 'Consumidor Final', 'B'),
                    ('IVA RESPONSABLE INSCRITO', 'IVA Liberado Ley 19.640', 'B'),
                    ('IVA RESPONSABLE INSCRITO', 'IVA No Alcanzado', 'B'),
                    ('IVA RESPONSABLE INSCRITO', 'Monotributista Social', 'A'),
                    ('IVA RESPONSABLE INSCRITO', 'Monotributo Trab. Indep. Promovido', 'A'),
                    ('IVA RESPONSABLE INSCRITO', 'Proveedor del Exterior', 'B'),
                    ('IVA RESPONSABLE INSCRITO', 'Responsable Inscripto', 'A'),
                    ('IVA RESPONSABLE INSCRITO', 'Responsable Monotributo', 'A'),
                    ('IVA RESPONSABLE INSCRITO', 'Sujeto Exento', 'B'),
                    ('IVA RESPONSABLE INSCRITO', 'Sujeto No Categorizado', 'B'),
                    ('IVA EXENTO', 'Cliente del Exterior', 'E'),
                    ('IVA EXENTO', 'Consumidor Final', 'C'),
                    ('IVA EXENTO', 'IVA Liberado Ley 19.640', 'C'),
                    ('IVA EXENTO', 'IVA No Alcanzado', 'C'),
                    ('IVA EXENTO', 'Monotributista Social', 'C'),
                    ('IVA EXENTO', 'Monotributo Trab. Indep. Promovido', 'C'),
                    ('IVA EXENTO', 'Proveedor del Exterior', 'C'),
                    ('IVA EXENTO', 'Responsable Inscripto', 'C'),
                    ('IVA EXENTO', 'Responsable Monotributo', 'C'),
                    ('IVA EXENTO', 'Sujeto Exento', 'C'),
                    ('IVA EXENTO', 'Sujeto No Categorizado', 'C'),
                    ('NO RESPONSABLE IVA', 'Cliente del Exterior', 'E'),
                    ('NO RESPONSABLE IVA', 'Consumidor Final', 'C'),
                    ('NO RESPONSABLE IVA', 'IVA Liberado Ley 19.640', 'C'),
                    ('NO RESPONSABLE IVA', 'IVA No Alcanzado', 'C'),
                    ('NO RESPONSABLE IVA', 'Monotributista Social', 'C'),
                    ('NO RESPONSABLE IVA', 'Monotributo Trab. Indep. Promovido', 'C'),
                    ('NO RESPONSABLE IVA', 'Proveedor del Exterior', 'C'),
                    ('NO RESPONSABLE IVA', 'Responsable Inscripto', 'C'),
                    ('NO RESPONSABLE IVA', 'Responsable Monotributo', 'C'),
                    ('NO RESPONSABLE IVA', 'Sujeto Exento', 'C'),
                    ('NO RESPONSABLE IVA', 'Sujeto No Categorizado', 'C'),
                    ('RESPONSABLE MONOTRIBUTO', 'Cliente del Exterior', 'E'),
                    ('RESPONSABLE MONOTRIBUTO', 'Consumidor Final', 'C'),
                    ('RESPONSABLE MONOTRIBUTO', 'IVA Liberado Ley 19.640', 'C'),
                    ('RESPONSABLE MONOTRIBUTO', 'IVA No Alcanzado', 'C'),
                    ('RESPONSABLE MONOTRIBUTO', 'Monotributista Social', 'C'),
                    ('RESPONSABLE MONOTRIBUTO', 'Monotributo Trab. Indep. Promovido', 'C'),
                    ('RESPONSABLE MONOTRIBUTO', 'Proveedor del Exterior', 'C'),
                    ('RESPONSABLE MONOTRIBUTO', 'Responsable Inscripto', 'C'),
                    ('RESPONSABLE MONOTRIBUTO', 'Responsable Monotributo', 'C'),
                    ('RESPONSABLE MONOTRIBUTO', 'Sujeto Exento', 'C'),
                    ('RESPONSABLE MONOTRIBUTO', 'Sujeto No Categorizado', 'C'),
                    ('MONOTRIBUTO TRABAJADOR INDEPENDIENTE PROMOVIDO', 'Cliente del Exterior', 'E'),
                    ('MONOTRIBUTO TRABAJADOR INDEPENDIENTE PROMOVIDO', 'Consumidor Final', 'C'),
                    ('MONOTRIBUTO TRABAJADOR INDEPENDIENTE PROMOVIDO', 'IVA Liberado Ley 19.640', 'C'),
                    ('MONOTRIBUTO TRABAJADOR INDEPENDIENTE PROMOVIDO', 'IVA No Alcanzado', 'C'),
                    ('MONOTRIBUTO TRABAJADOR INDEPENDIENTE PROMOVIDO', 'Monotributista Social', 'C'),
                    ('MONOTRIBUTO TRABAJADOR INDEPENDIENTE PROMOVIDO', 'Monotributo Trab. Indep. Promovido', 'C'),
                    ('MONOTRIBUTO TRABAJADOR INDEPENDIENTE PROMOVIDO', 'Proveedor del Exterior', 'C'),
                    ('MONOTRIBUTO TRABAJADOR INDEPENDIENTE PROMOVIDO', 'Responsable Inscripto', 'C'),
                    ('MONOTRIBUTO TRABAJADOR INDEPENDIENTE PROMOVIDO', 'Responsable Monotributo', 'C'),
                    ('MONOTRIBUTO TRABAJADOR INDEPENDIENTE PROMOVIDO', 'Sujeto Exento', 'C'),
                    ('MONOTRIBUTO TRABAJADOR INDEPENDIENTE PROMOVIDO', 'Sujeto No Categorizado', 'C'),
                    ('MONOTRIBUTISTA SOCIAL', 'Cliente del Exterior', 'E'),
                    ('MONOTRIBUTISTA SOCIAL', 'Consumidor Final', 'C'),
                    ('MONOTRIBUTISTA SOCIAL', 'IVA Liberado Ley 19.640', 'C'),
                    ('MONOTRIBUTISTA SOCIAL', 'IVA No Alcanzado', 'C'),
                    ('MONOTRIBUTISTA SOCIAL', 'Monotributista Social', 'C'),
                    ('MONOTRIBUTISTA SOCIAL', 'Monotributo Trab. Indep. Promovido', 'C'),
                    ('MONOTRIBUTISTA SOCIAL', 'Proveedor del Exterior', 'C'),
                    ('MONOTRIBUTISTA SOCIAL', 'Responsable Inscripto', 'C'),
                    ('MONOTRIBUTISTA SOCIAL', 'Responsable Monotributo', 'C'),
                    ('MONOTRIBUTISTA SOCIAL', 'Sujeto Exento', 'C'),
                    ('MONOTRIBUTISTA SOCIAL', 'Sujeto No Categorizado', 'C')
                ) AS r (emisor, receptor, letra);
                """);

            // La carga inicial de categorías de IVA puso "C. Final" como abreviatura de Sujeto Exento.
            migrationBuilder.Sql("""
                UPDATE "CategoriasIva" SET "Abreviatura" = 'Exento'
                WHERE "CodigoArca" = 4 AND "Nombre" = 'Sujeto Exento' AND "Abreviatura" = 'C. Final';
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ReglasLetraComprobante");
        }
    }
}
