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

                pagina.Header().Element(contenedor => AgregarEncabezado(contenedor, factura));

                pagina.Content().PaddingTop(10).Column(columna =>
                {
                    columna.Spacing(14);
                    columna.Item().Element(contenedor => AgregarDatosDelCliente(contenedor, factura));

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
                        if (factura.CotizacionEmision is decimal cotizacion)
                            totales.Item().AlignRight().PaddingTop(4).Text(
                                $"Total equivalente: {Moneda(factura.ImporteTotal * cotizacion, "ARS")}, a {Moneda(cotizacion, "ARS")} por dólar al emitirla.")
                                .FontSize(9).FontColor(Colors.Grey.Darken2);
                    });
                });

                pagina.Footer().AlignCenter().Text("Itinera");
            });
        }).GeneratePdf();
    }

    private static string NombreDelGrupo(DetalleFacturaResponse detalle)
        => detalle.Grupo ?? (detalle.EsDescuento ? "Descuentos" : "Conceptos");

    /// <summary>Código de ARCA del tipo de comprobante "Factura" según su letra.</summary>
    private static readonly Dictionary<string, string> CodigosFactura = new()
    {
        ["A"] = "001",
        ["B"] = "006",
        ["C"] = "011",
        ["E"] = "019",
        ["M"] = "051"
    };

    /// <summary>Como el modelo de ARCA: la agencia a la izquierda, la letra al centro y el comprobante a la derecha.</summary>
    private static void AgregarEncabezado(IContainer contenedor, FacturaResponse factura)
    {
        contenedor.Border(1).BorderColor(Colors.Grey.Darken2).Row(fila =>
        {
            fila.RelativeItem().Padding(10).Column(agencia =>
            {
                agencia.Item().Text(factura.EmpresaNombre).Bold().FontSize(17);
                if (!string.IsNullOrWhiteSpace(factura.EmpresaTelefono))
                    agencia.Item().Text($"Tel.: {factura.EmpresaTelefono}").FontSize(9);
                agencia.Item().PaddingTop(4).Text(factura.EmpresaCondicionIva.ToUpperInvariant()).FontSize(9).SemiBold();
            });

            fila.ConstantItem(64).BorderLeft(1).BorderRight(1).BorderBottom(1).BorderColor(Colors.Grey.Darken2)
                .AlignCenter().Column(letra =>
                {
                    if (factura.Letra is null)
                        return;

                    letra.Item().AlignCenter().Text(factura.Letra).Bold().FontSize(30);
                    letra.Item().AlignCenter().PaddingBottom(4)
                        .Text($"COD. {CodigosFactura.GetValueOrDefault(factura.Letra, "—")}").FontSize(7).Bold();
                });

            fila.RelativeItem().Padding(10).Column(comprobante =>
            {
                comprobante.Item().Text("FACTURA").Bold().FontSize(13);
                comprobante.Item().PaddingTop(6).Text(texto =>
                {
                    texto.Span("Nº: ").FontSize(10);
                    texto.Span(factura.PuntoVenta is int puntoVenta && factura.NumeroComprobante is int numero
                        ? $"{puntoVenta:00000} - {numero:000000}"
                        : factura.Numero).Bold().FontSize(12);
                });
                comprobante.Item().Text($"Fecha: {FechaComercial.Desde(factura.FechaEmision):dd/MM/yyyy}");
                if (!string.IsNullOrWhiteSpace(factura.EmpresaCuit))
                    comprobante.Item().PaddingTop(4).Text($"C.U.I.T.: {factura.EmpresaCuit}").FontSize(9);
            });
        });
    }

    private static void AgregarDatosDelCliente(IContainer contenedor, FacturaResponse factura)
    {
        contenedor.Border(1).BorderColor(Colors.Grey.Darken2).Padding(10).Row(fila =>
        {
            fila.RelativeItem().Column(cliente =>
            {
                cliente.Spacing(2);
                Dato(cliente, "Nombre", factura.ClienteNombre, negrita: true);
                if (factura.ClienteTipoDocumento is TipoDocumento tipo && factura.ClienteDocumento is string documento)
                    Dato(cliente, tipo == TipoDocumento.Cuit ? "C.U.I.T." : "D.N.I.", Documento(tipo, documento));
                if (!string.IsNullOrWhiteSpace(factura.ClienteEmail))
                    Dato(cliente, "Email", factura.ClienteEmail);
            });
            fila.RelativeItem().Column(condiciones =>
            {
                condiciones.Spacing(2);
                if (factura.ClienteCategoriaIva is string categoria)
                    Dato(condiciones, "Cond. IVA", categoria);
                Dato(condiciones, "Fecha Vto.", $"{factura.FechaVencimiento:dd/MM/yyyy}");
                Dato(condiciones, "Moneda", "DÓLARES");
                Dato(condiciones, "Propuesta", $"#{factura.PropuestaId}");
            });
        });
    }

    private static void Dato(ColumnDescriptor columna, string etiqueta, string valor, bool negrita = false)
        => columna.Item().Row(fila =>
        {
            fila.ConstantItem(70).Text($"{etiqueta}:").FontSize(9).FontColor(Colors.Grey.Darken2);
            var texto = fila.RelativeItem().Text(valor).FontSize(9);
            if (negrita)
                texto.Bold();
        });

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
