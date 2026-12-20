using Itinera.Api.Services.Exportacion;
using Itinera.Domain.Common;
using Itinera.Domain.Facturacion;
using Itinera.Application.Facturacion.Dtos;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using static Itinera.Api.Services.Exportacion.FormatoPdf;

namespace Itinera.Api.Services.Facturacion;

public sealed class GeneradorPdfFactura
{
    public byte[] Generar(FacturaResponse factura)
    {
        QuestPDF.Settings.License = LicenseType.Community;

        return Document.Create(documento =>
        {
            documento.Page(pagina =>
            {
                pagina.Size(PageSizes.A4);
                pagina.Margin(40);
                pagina.DefaultTextStyle(estilo => estilo.FontSize(10));

                pagina.Header().Column(columna =>
                {
                    columna.Item().Text(factura.EmpresaNombre).Bold().FontSize(18);
                    columna.Item().Text("Factura interna").FontSize(11).FontColor(Colors.Grey.Darken2);
                });

                pagina.Content().PaddingTop(24).Column(columna =>
                {
                    columna.Spacing(14);
                    columna.Item().Row(fila =>
                    {
                        fila.RelativeItem().Column(datos =>
                        {
                            datos.Item().Text($"Factura {factura.Numero}").Bold().FontSize(16);
                            datos.Item().Text($"Propuesta #{factura.PropuestaId}");
                            datos.Item().Text($"Cliente: {factura.ClienteNombre}");
                        });
                        fila.ConstantItem(180).Column(datos =>
                        {
                            datos.Item().Text($"Emisión: {FechaComercial.Desde(factura.FechaEmision):dd/MM/yyyy}");
                            datos.Item().Text($"Vencimiento: {factura.FechaVencimiento:dd/MM/yyyy}");
                            datos.Item().Text($"Estado: {factura.Estado}");
                        });
                    });

                    columna.Item().Table(tabla =>
                    {
                        tabla.ColumnsDefinition(columnas =>
                        {
                            columnas.RelativeColumn(4);
                            columnas.RelativeColumn(1);
                            columnas.RelativeColumn(2);
                            columnas.RelativeColumn(2);
                        });

                        tabla.Header(encabezado =>
                        {
                            encabezado.Cell().Element(EstiloEncabezado).Text("Concepto");
                            encabezado.Cell().Element(EstiloEncabezado).AlignRight().Text("Cantidad");
                            encabezado.Cell().Element(EstiloEncabezado).AlignRight().Text("Precio");
                            encabezado.Cell().Element(EstiloEncabezado).AlignRight().Text("Subtotal");
                        });

                        var grupos = factura.Detalles.GroupBy(NombreDelGrupo).ToList();
                        var conEncabezados = grupos.Count > 1 || factura.Detalles.Any(detalle => detalle.Grupo is not null);

                        foreach (var grupo in grupos)
                        {
                            if (conEncabezados)
                                AgregarEncabezadoDeGrupo(tabla, grupo.Key, grupo.Sum(detalle => detalle.SubTotal));
                            foreach (var detalle in grupo)
                                AgregarDetalle(tabla, detalle, conEncabezados ? 12 : 0);
                        }
                    });

                    columna.Item().AlignRight().Column(totales =>
                    {
                        totales.Item().AlignRight().Text($"Total: {Moneda(factura.ImporteTotal)}").Bold().FontSize(13);
                        totales.Item().AlignRight().Text($"Saldo pendiente: {Moneda(factura.SaldoPendiente)}");
                        if (factura.CotizacionEmision is decimal cotizacion)
                            totales.Item().AlignRight().PaddingTop(4).Text(
                                $"Total equivalente: {Moneda(factura.ImporteTotal * cotizacion, "ARS")}, a {Moneda(cotizacion, "ARS")} por dólar al emitirla.")
                                .FontSize(9).FontColor(Colors.Grey.Darken2);
                    });

                    columna.Item().Text("Pagos registrados").Bold().FontSize(12);
                    if (factura.Pagos.Count == 0)
                    {
                        columna.Item().Text("No hay pagos registrados.");
                    }
                    else
                    {
                        foreach (var pago in factura.Pagos)
                        {
                            columna.Item().Text(
                                $"{pago.Fecha:dd/MM/yyyy} · {pago.MedioPago} · {DescribirImporte(pago)}");
                        }
                    }
                });

                pagina.Footer().AlignCenter().Text("Itinera");
            });
        }).GeneratePdf();
    }

    private static string NombreDelGrupo(DetalleFacturaResponse detalle)
        => detalle.Grupo ?? (detalle.EsDescuento ? "Descuentos" : "Conceptos");

    private static string DescribirImporte(PagoResponse pago)
        => pago.CotizacionAplicada is decimal cotizacion
            ? $"{Moneda(pago.ImporteRecibido, "ARS")} a {Importe(cotizacion)} = {Moneda(pago.Importe)}"
            : Moneda(pago.Importe);

    private static void AgregarEncabezadoDeGrupo(TableDescriptor tabla, string nombre, decimal subtotal)
    {
        tabla.Cell().ColumnSpan(3).Element(EstiloGrupo).Text(nombre).Bold();
        tabla.Cell().Element(EstiloGrupo).AlignRight().Text(Moneda(subtotal)).Bold();
    }

    private static void AgregarDetalle(TableDescriptor tabla, DetalleFacturaResponse detalle, float sangria)
    {
        tabla.Cell().Element(EstiloCelda).PaddingLeft(sangria).Text(detalle.Porcentaje is decimal porcentaje
            ? $"{detalle.Descripcion} ({Cantidad(porcentaje)}% del {(detalle.EsDescuento ? "subtotal" : "costo del viaje")})"
            : detalle.Descripcion);
        tabla.Cell().Element(EstiloCelda).AlignRight().Text(Cantidad(detalle.Cantidad));
        tabla.Cell().Element(EstiloCelda).AlignRight().Text(Moneda(detalle.PrecioUnitario));
        tabla.Cell().Element(EstiloCelda).AlignRight().Text(Moneda(detalle.SubTotal));
    }

    private static IContainer EstiloGrupo(IContainer contenedor)
        => contenedor
            .Background(Colors.Grey.Lighten4)
            .BorderBottom(1)
            .BorderColor(Colors.Grey.Lighten2)
            .Padding(5);

    private static IContainer EstiloEncabezado(IContainer contenedor)
        => contenedor
            .Background(Colors.Grey.Lighten2)
            .BorderBottom(1)
            .Padding(5);

    private static IContainer EstiloCelda(IContainer contenedor)
        => contenedor
            .BorderBottom(1)
            .BorderColor(Colors.Grey.Lighten2)
            .Padding(5);
}
