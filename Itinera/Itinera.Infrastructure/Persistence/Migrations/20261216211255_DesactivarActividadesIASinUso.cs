using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Itinera.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class DesactivarActividadesIASinUso : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Antes se guardaban también las actividades de las alternativas descartadas.
            migrationBuilder.Sql("""
                UPDATE "Actividades" AS a SET "Activo" = FALSE
                WHERE a."GeneradoPorIA" AND a."Activo"
                  AND NOT EXISTS (SELECT 1 FROM "ActividadesDestinoItinerario" AS i WHERE i."ActividadId" = a."Id")
                  AND NOT EXISTS (SELECT 1 FROM "PropuestasActividades" AS p WHERE p."ActividadId" = a."Id");
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // No se puede distinguir cuáles desactivó esta migración; se reactivan desde la base si hace falta.
        }
    }
}
