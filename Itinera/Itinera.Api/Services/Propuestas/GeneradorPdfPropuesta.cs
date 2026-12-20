using Itinera.Application.Propuestas.Dtos;
using Itinera.Domain.Common;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using static Itinera.Api.Services.Exportacion.FormatoPdf;

namespace Itinera.Api.Services.Propuestas;

/// <summary>
/// Documento para entregarle al cliente. No incluye datos internos, como el presupuesto o las etiquetas.
/// </summary>
public sealed class GeneradorPdfPropuesta
{
    public byte[] Generar(PropuestaResponse propuesta)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        return Document.Create(documento => documento.Page(pagina =>
        {
            pagina.Size(PageSizes.A4);
            pagina.Margin(40);
            pagina.DefaultTextStyle(estilo => estilo.FontSize(10));

            pagina.Header().Column(columna =>
            {
                columna.Item().Text(propuesta.EmpresaNombre).Bold().FontSize(18);
                columna.Item().Text("Propuesta de viaje").FontSize(11).FontColor(Colors.Grey.Darken2);
            });

            pagina.Content().PaddingVertical(24).Column(columna =>
            {
                columna.Spacing(18);
                columna.Item().Element(contenedor => AgregarDatosDelViaje(contenedor, propuesta));

                foreach (var destino in propuesta.Destinos)
                    AgregarDestino(columna, destino);

                columna.Item().Element(contenedor => AgregarPrecio(contenedor, propuesta));
            });

            pagina.Footer().Row(fila =>
            {
                fila.RelativeItem().Text(DescribirContacto(propuesta)).FontSize(9).FontColor(Colors.Grey.Darken2);
                fila.ConstantItem(80).AlignRight().Text(texto =>
                {
                    texto.DefaultTextStyle(estilo => estilo.FontSize(9).FontColor(Colors.Grey.Darken2));
                    texto.CurrentPageNumber();
                    texto.Span(" / ");
                    texto.TotalPages();
                });
            });
        })).GeneratePdf();
    }

    private static void AgregarDatosDelViaje(IContainer contenedor, PropuestaResponse propuesta)
        => contenedor.Column(datos =>
        {
            datos.Spacing(3);
            datos.Item().Text(string.Join(" · ", propuesta.Destinos.Select(destino => destino.Descripcion))).Bold().FontSize(16);
            datos.Item().Text($"Preparada para {propuesta.ClienteNombre}");
            datos.Item().Text(
                $"Del {Fecha(propuesta.FechaInicio)} al {Fecha(propuesta.FechaFin)} · {DescribirViajeros(propuesta.CantidadViajeros)}");
            datos.Item().Text($"Propuesta #{propuesta.Id}").FontColor(Colors.Grey.Darken2);

            if (propuesta.Estado == nameof(EstadoPropuesta.Borrador))
                datos.Item().PaddingTop(6).Text("Borrador: el itinerario y el precio pueden cambiar.").Italic();
        });

    private static void AgregarDestino(ColumnDescriptor columna, DestinoPropuestaResponse destino)
    {
        if (destino.Itinerario is not { } itinerario)
            return;

        columna.Item().Column(seccion =>
        {
            seccion.Spacing(10);
            seccion.Item().EnsureSpace(90).Background(Colors.Grey.Lighten3).Padding(8).Row(fila =>
            {
                fila.RelativeItem().Text(texto =>
                {
                    texto.Span(destino.Descripcion).Bold().FontSize(13);
                    texto.Span($"   {Fecha(destino.FechaLlegada)} al {Fecha(destino.FechaPartida)}")
                        .FontColor(Colors.Grey.Darken2);
                });
                fila.ConstantItem(110).AlignRight().AlignMiddle().Text(Moneda(itinerario.Costo)).Bold();
            });

            foreach (var dia in itinerario.Actividades.GroupBy(actividad => DateOnly.FromDateTime(actividad.FechaHoraInicio)))
                seccion.Item().Element(contenedor => AgregarDia(contenedor, dia.Key, dia));
        });
    }

    private static void AgregarDia(
        IContainer contenedor, DateOnly fecha, IEnumerable<ActividadItinerarioResponse> actividades)
        => contenedor.PaddingLeft(8).Column(dia =>
        {
            dia.Spacing(6);
            dia.Item().EnsureSpace(50).Text(Dia(fecha)).Bold();

            foreach (var actividad in actividades)
                dia.Item().ShowEntire().Row(fila =>
                {
                    fila.ConstantItem(45).Text($"{actividad.FechaHoraInicio:HH\\:mm}").FontColor(Colors.Grey.Darken2);
                    fila.RelativeItem().Column(detalle =>
                    {
                        detalle.Item().Text(texto =>
                        {
                            texto.Span(actividad.Nombre).SemiBold();
                            texto.Span($" · {Duracion(actividad.DuracionEstimada)}").FontColor(Colors.Grey.Darken2);
                        });

                        if (!string.IsNullOrWhiteSpace(actividad.Descripcion) && actividad.Descripcion != actividad.Nombre)
                            detalle.Item().Text(actividad.Descripcion).FontSize(9).FontColor(Colors.Grey.Darken2);
                    });
                });
        });

    private static void AgregarPrecio(IContainer contenedor, PropuestaResponse propuesta)
        => contenedor.ShowEntire().BorderTop(1).PaddingTop(10).AlignRight().Column(precio =>
        {
            precio.Item().AlignRight().Text($"Precio del viaje: {Moneda(propuesta.PresupuestoUsado)}").Bold().FontSize(14);

            if (propuesta.CantidadViajeros > 1)
                precio.Item().AlignRight().Text(
                    $"{Moneda(propuesta.PresupuestoUsado / propuesta.CantidadViajeros)} por viajero")
                    .FontColor(Colors.Grey.Darken2);
        });

    private static string DescribirViajeros(int cantidad) => cantidad == 1 ? "1 viajero" : $"{cantidad} viajeros";

    private static string DescribirContacto(PropuestaResponse propuesta)
        => string.Join(" · ", new[] { propuesta.EmpleadoNombre, propuesta.EmpleadoEmail, propuesta.EmpresaTelefono }
            .Where(dato => !string.IsNullOrWhiteSpace(dato)));
}
