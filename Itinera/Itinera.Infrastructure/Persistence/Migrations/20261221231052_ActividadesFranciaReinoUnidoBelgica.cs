using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Itinera.Infrastructure.Persistence.Migrations
{
    /// <summary>
    /// Carga las cinco actividades más conocidas de Francia, Inglaterra (Reino Unido) y Bélgica.
    /// Solo usa los destinos que ya existen y no duplica una actividad con el mismo nombre.
    /// </summary>
    public partial class ActividadesFranciaReinoUnidoBelgica : Migration
    {
        private const string Actividades = """
            (VALUES
                ('Francia', 'París', 'Subida a la Torre Eiffel', 'Ascenso en ascensor hasta la cima, con vista panorámica de París.', 45, 120),
                ('Francia', 'París', 'Museo del Louvre', 'Visita con entrada programada: la Gioconda, la Victoria de Samotracia y la Venus de Milo.', 25, 180),
                ('Francia', 'París', 'Palacio de Versalles', 'Excursión de medio día al palacio, la Galería de los Espejos y los jardines.', 35, 240),
                ('Francia', 'París', 'Crucero por el Sena', 'Paseo en barco por el río, frente a Notre-Dame, el Louvre y la Torre Eiffel.', 20, 60),
                ('Francia', 'París', 'Catedral de Notre-Dame y la Île de la Cité', 'Recorrido por la catedral restaurada y la isla donde nació la ciudad.', 0, 90),
                ('Reino Unido', 'Londres', 'Torre de Londres y las Joyas de la Corona', 'Visita a la fortaleza medieval junto al Támesis y a las joyas de la monarquía.', 45, 180),
                ('Reino Unido', 'Londres', 'London Eye', 'Vuelta completa en la noria a orillas del Támesis, con vista de toda la ciudad.', 45, 45),
                ('Reino Unido', 'Londres', 'Museo Británico', 'Recorrido por la Piedra de Rosetta, las momias egipcias y los mármoles del Partenón.', 0, 180),
                ('Reino Unido', 'Londres', 'Abadía de Westminster y Big Ben', 'Visita a la abadía de las coronaciones y paseo frente al Parlamento.', 40, 120),
                ('Reino Unido', 'Londres', 'Cambio de guardia en el Palacio de Buckingham', 'Ceremonia de relevo de la Guardia Real frente al palacio.', 0, 60),
                ('Bélgica', 'Bruselas', 'Grand-Place y Manneken Pis', 'Paseo guiado por la plaza mayor, las galerías reales y la estatua más famosa de la ciudad.', 15, 120),
                ('Bélgica', 'Bruselas', 'Atomium', 'Visita al monumento de la Exposición de 1958, con mirador en la esfera superior.', 20, 90),
                ('Bélgica', 'Brujas', 'Paseo en barco por los canales de Brujas', 'Recorrido por los canales del casco histórico, patrimonio de la UNESCO.', 15, 30),
                ('Bélgica', 'Brujas', 'Campanario de Brujas', 'Subida de 366 escalones a la torre del Markt, con vista de la ciudad.', 18, 60),
                ('Bélgica', 'Gante', 'Castillo de los Condes de Flandes', 'Visita a la fortaleza medieval del Gravensteen, en el centro de Gante.', 15, 90)
            ) AS carga (pais, ciudad, nombre, descripcion, costo, duracion)
            """;

        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql($"""
                INSERT INTO "Actividades" ("DestinoId", "Nombre", "Descripcion", "CostoBase", "DuracionEstimada", "GeneradoPorIA", "Activo")
                SELECT destino."Id", carga.nombre, carga.descripcion, carga.costo, carga.duracion, FALSE, TRUE
                FROM {Actividades}
                CROSS JOIN LATERAL (
                    SELECT d."Id"
                    FROM "Destinos" AS d
                    JOIN "Ciudades" AS c ON c."Id" = d."CiudadId"
                    JOIN "Paises" AS p ON p."Id" = c."PaisId"
                    WHERE lower(trim(p."Nombre")) = lower(carga.pais)
                      AND lower(trim(c."Nombre")) = lower(carga.ciudad)
                      AND d."Activo"
                    ORDER BY d."Id"
                    LIMIT 1) AS destino
                WHERE NOT EXISTS (
                    SELECT 1 FROM "Actividades" AS a
                    WHERE a."DestinoId" = destino."Id" AND lower(trim(a."Nombre")) = lower(carga.nombre));
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Solo se borran las que ninguna propuesta usa; las demás quedan.
            migrationBuilder.Sql($"""
                DELETE FROM "Actividades" AS a
                USING {Actividades}
                WHERE NOT a."GeneradoPorIA"
                  AND a."Nombre" = carga.nombre
                  AND NOT EXISTS (SELECT 1 FROM "ActividadesDestinoItinerario" AS i WHERE i."ActividadId" = a."Id")
                  AND NOT EXISTS (SELECT 1 FROM "PropuestasActividades" AS p WHERE p."ActividadId" = a."Id");
                """);
        }
    }
}
