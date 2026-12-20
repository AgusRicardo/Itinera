using ClosedXML.Excel;

namespace Itinera.Api.Services.Exportacion;

public sealed record ColumnaExcel<T>(string Titulo, Func<T, object?> Valor, string? Formato = null);

public sealed class ExportadorExcel
{
    public const string TipoContenido = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
    public const string FormatoFecha = "dd/mm/yyyy";
    public const string FormatoFechaHora = "dd/mm/yyyy hh:mm";
    public const string FormatoMoneda = "\"USD\" #,##0.00";

    public byte[] Generar<T>(string hoja, IReadOnlyList<ColumnaExcel<T>> columnas, IEnumerable<T> filas)
    {
        using var libro = new XLWorkbook();
        var planilla = libro.Worksheets.Add(hoja);

        for (var columna = 0; columna < columnas.Count; columna++)
            planilla.Cell(1, columna + 1).Value = columnas[columna].Titulo;

        var fila = 2;
        foreach (var elemento in filas)
        {
            for (var columna = 0; columna < columnas.Count; columna++)
                planilla.Cell(fila, columna + 1).Value = XLCellValue.FromObject(columnas[columna].Valor(elemento));
            fila++;
        }

        for (var columna = 0; columna < columnas.Count; columna++)
        {
            if (columnas[columna].Formato is string formato)
                planilla.Column(columna + 1).Style.NumberFormat.Format = formato;
        }

        var encabezado = planilla.Range(1, 1, 1, columnas.Count);
        encabezado.Style.Font.Bold = true;
        encabezado.SetAutoFilter();
        planilla.SheetView.FreezeRows(1);
        planilla.Columns().AdjustToContents();

        using var memoria = new MemoryStream();
        libro.SaveAs(memoria);

        return memoria.ToArray();
    }

    public static string NombreArchivo(string prefijo)
        => $"{prefijo}-{DateTime.Now:yyyy-MM-dd}.xlsx";
}
