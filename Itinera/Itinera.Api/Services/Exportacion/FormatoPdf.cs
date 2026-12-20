using System.Globalization;

namespace Itinera.Api.Services.Exportacion;

/// <summary>
/// Formato de los PDF. No usa la cultura del servidor, porque el contenedor puede correr sin esos datos.
/// </summary>
public static class FormatoPdf
{
    private static readonly string[] Dias =
        ["Domingo", "Lunes", "Martes", "Miércoles", "Jueves", "Viernes", "Sábado"];
    private static readonly NumberFormatInfo Formato = new()
    {
        NumberDecimalSeparator = ",",
        NumberGroupSeparator = "."
    };

    public static string Moneda(decimal importe, string moneda = "USD") => $"{moneda} {Importe(importe)}";

    public static string Importe(decimal importe) => importe.ToString("N2", Formato);

    public static string Cantidad(decimal cantidad) => cantidad.ToString("0.##", Formato);

    public static string Dia(DateOnly fecha) => $"{Dias[(int)fecha.DayOfWeek]} {Fecha(fecha)}";

    public static string Fecha(DateOnly fecha) => fecha.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);

    public static string Duracion(int minutos)
        => (minutos / 60, minutos % 60) switch
        {
            (0, var resto) => $"{resto} min",
            (var horas, 0) => $"{horas} h",
            var (horas, resto) => $"{horas} h {resto} min"
        };
}
