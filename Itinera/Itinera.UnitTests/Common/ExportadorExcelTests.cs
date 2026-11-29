using ClosedXML.Excel;
using Itinera.Api.Services.Exportacion;
using Xunit;

namespace Itinera.UnitTests.Common;

public sealed class ExportadorExcelTests
{
    private sealed record Fila(string Numero, DateTime Emision, decimal Total);

    private static readonly ColumnaExcel<Fila>[] Columnas =
    [
        new("Factura", fila => fila.Numero),
        new("Emisión", fila => fila.Emision, ExportadorExcel.FormatoFecha),
        new("Total", fila => fila.Total, ExportadorExcel.FormatoMoneda)
    ];

    [Fact]
    public void Genera_una_fila_de_encabezado_y_una_por_elemento()
    {
        var contenido = new ExportadorExcel().Generar("Facturas",
            Columnas,
            [new Fila("F-0001", new DateTime(2026, 11, 3), 1234.5m), new Fila("F-0002", new DateTime(2026, 11, 4), 10m)]);

        using var libro = new XLWorkbook(new MemoryStream(contenido));
        var hoja = libro.Worksheet("Facturas");

        Assert.Equal(["Factura", "Emisión", "Total"], hoja.Row(1).Cells(1, 3).Select(celda => celda.GetString()));
        Assert.Equal(3, hoja.LastRowUsed()!.RowNumber());
        Assert.Equal("F-0001", hoja.Cell(2, 1).GetString());
        Assert.Equal(new DateTime(2026, 11, 3), hoja.Cell(2, 2).GetDateTime());
        Assert.Equal(1234.5, hoja.Cell(2, 3).GetDouble());
        Assert.Equal(ExportadorExcel.FormatoMoneda, hoja.Cell(2, 3).Style.NumberFormat.Format);
    }

    [Fact]
    public void Sin_resultados_genera_solo_el_encabezado()
    {
        var contenido = new ExportadorExcel().Generar("Facturas", Columnas, []);

        using var libro = new XLWorkbook(new MemoryStream(contenido));

        Assert.Equal(1, libro.Worksheet("Facturas").LastRowUsed()!.RowNumber());
    }
}
