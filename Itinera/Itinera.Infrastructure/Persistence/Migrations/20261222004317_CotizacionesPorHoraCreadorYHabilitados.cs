using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Itinera.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class CotizacionesPorHoraCreadorYHabilitados : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Cotizaciones_EmpresaId_Fecha",
                table: "Cotizaciones");

            migrationBuilder.AddColumn<int>(
                name: "EmpleadoCreadorId",
                table: "Propuestas",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Habilitado",
                table: "Destinos",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "FechaRegistro",
                table: "Cotizaciones",
                type: "timestamp with time zone",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "RegistradoPor",
                table: "Cotizaciones",
                type: "character varying(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Habilitada",
                table: "Actividades",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.CreateIndex(
                name: "IX_Propuestas_EmpleadoCreadorId",
                table: "Propuestas",
                column: "EmpleadoCreadorId");

            migrationBuilder.CreateIndex(
                name: "IX_Cotizaciones_EmpresaId_Fecha_FechaRegistro",
                table: "Cotizaciones",
                columns: new[] { "EmpresaId", "Fecha", "FechaRegistro" });

            migrationBuilder.AddForeignKey(
                name: "FK_Propuestas_Empleados_EmpleadoCreadorId",
                table: "Propuestas",
                column: "EmpleadoCreadorId",
                principalTable: "Empleados",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            // Las cotizaciones ya cargadas toman como hora de registro el mediodía de su fecha y,
            // como no se sabía quién las cargó, el primer administrador de la agencia.
            migrationBuilder.Sql("""
                UPDATE "Cotizaciones" SET "FechaRegistro" = "Fecha"::timestamp + interval '12 hours';

                UPDATE "Cotizaciones" AS c
                SET "RegistradoPor" = (
                    SELECT u."Nombre"
                    FROM "UsuariosSeguridad" AS u
                    JOIN "UsuariosEmpleados" AS ue ON ue."UsuarioId" = u."Id"
                    JOIN "Empleados" AS e ON e."Id" = ue."EmpleadoId"
                    JOIN "UsuarioComponentRoles" AS ucr ON ucr."UsuarioComponentId" = u."Id"
                    JOIN "Roles" AS r ON r."Id" = ucr."RolId"
                    WHERE r."Nombre" = 'Administrador' AND e."EmpresaId" = c."EmpresaId"
                    ORDER BY u."FechaRegistracion", u."Id"
                    LIMIT 1)
                WHERE c."RegistradoPor" IS NULL;
                """);

            // El creador de cada propuesta: el empleado del usuario que la registró o, si no se sabe, el responsable.
            migrationBuilder.Sql("""
                UPDATE "Propuestas" AS p
                SET "EmpleadoCreadorId" = coalesce(
                    (SELECT ue."EmpleadoId" FROM "UsuariosEmpleados" AS ue WHERE ue."UsuarioId" = p."UsuarioRegistracionId"),
                    p."EmpleadoId")
                WHERE p."EmpleadoCreadorId" IS NULL;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Propuestas_Empleados_EmpleadoCreadorId",
                table: "Propuestas");

            migrationBuilder.DropIndex(
                name: "IX_Propuestas_EmpleadoCreadorId",
                table: "Propuestas");

            migrationBuilder.DropIndex(
                name: "IX_Cotizaciones_EmpresaId_Fecha_FechaRegistro",
                table: "Cotizaciones");

            migrationBuilder.DropColumn(
                name: "EmpleadoCreadorId",
                table: "Propuestas");

            migrationBuilder.DropColumn(
                name: "Habilitado",
                table: "Destinos");

            migrationBuilder.DropColumn(
                name: "FechaRegistro",
                table: "Cotizaciones");

            migrationBuilder.DropColumn(
                name: "RegistradoPor",
                table: "Cotizaciones");

            migrationBuilder.DropColumn(
                name: "Habilitada",
                table: "Actividades");

            migrationBuilder.CreateIndex(
                name: "IX_Cotizaciones_EmpresaId_Fecha",
                table: "Cotizaciones",
                columns: new[] { "EmpresaId", "Fecha" },
                unique: true);
        }
    }
}
