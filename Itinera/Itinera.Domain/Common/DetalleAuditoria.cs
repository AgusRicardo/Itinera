using System.Globalization;

namespace Itinera.Domain.Common;

/// <summary>
/// Arma el texto que se guarda en el detalle de la auditoría: qué valor tenía cada campo y cuál tiene ahora.
/// </summary>
public static class DetalleAuditoria
{
    public const int LargoMaximo = 2000;

    private const string Oculto = "(oculto)";
    private const string Vacio = "(vacío)";
    private static readonly HashSet<string> CamposSensibles = ["PasswordHash"];

    public static string DescribirCambios(IEnumerable<(string Campo, object? Anterior, object? Nuevo)> cambios)
        => Recortar(string.Join("; ", cambios.Select(cambio =>
            $"{cambio.Campo}: {Mostrar(cambio.Campo, cambio.Anterior)} → {Mostrar(cambio.Campo, cambio.Nuevo)}")));

    public static string DescribirValores(IEnumerable<(string Campo, object? Valor)> valores)
        => Recortar(string.Join("; ", valores.Select(valor => $"{valor.Campo}: {Mostrar(valor.Campo, valor.Valor)}")));

    public static string FormatearImporte(decimal importe)
        => importe.ToString("0.##", CultureInfo.InvariantCulture);

    private static string Mostrar(string campo, object? valor)
    {
        if (CamposSensibles.Contains(campo))
            return Oculto;

        var texto = valor switch
        {
            null => null,
            DateTime fecha => fecha.ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture),
            DateOnly fecha => fecha.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture),
            decimal importe => FormatearImporte(importe),
            bool logico => logico ? "Sí" : "No",
            IFormattable formateable => formateable.ToString(null, CultureInfo.InvariantCulture),
            _ => valor.ToString()
        };

        return string.IsNullOrWhiteSpace(texto) ? Vacio : texto;
    }

    private static string Recortar(string texto)
        => texto.Length <= LargoMaximo ? texto : texto[..(LargoMaximo - 1)] + "…";
}
