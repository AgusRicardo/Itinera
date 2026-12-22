using Itinera.Domain.Common;

namespace Itinera.Domain.Facturacion;

/// <summary>
/// Cuántos pesos vale un dólar desde un día, según la agencia. Rige hasta que se cargue otra:
/// si se cargan varias el mismo día, vale la última.
/// </summary>
public class Cotizacion
{
    public int Id { get; private set; }
    public int EmpresaId { get; private set; }
    public DateOnly Fecha { get; private set; }
    public decimal Valor { get; private set; }

    /// <summary>Cuándo se cargó, con hora: desempata las cotizaciones de un mismo día.</summary>
    public DateTime FechaRegistro { get; private set; }

    /// <summary>Nombre de quien la cargó; se guarda como texto porque los usuarios son del módulo de seguridad.</summary>
    public string? RegistradoPor { get; private set; }

    private Cotizacion()
    {
    }

    public Cotizacion(int empresaId, DateOnly fecha, decimal valor, string? registradoPor = null)
    {
        if (empresaId <= 0)
            throw new ArgumentOutOfRangeException(nameof(empresaId));
        if (fecha > DateOnly.FromDateTime(FechaComercial.Hoy()))
            throw new ArgumentException("La fecha de la cotización no puede ser futura.", nameof(fecha));

        EmpresaId = empresaId;
        Fecha = fecha;
        FechaRegistro = DateTime.UtcNow;
        RegistradoPor = string.IsNullOrWhiteSpace(registradoPor) ? null : registradoPor.Trim();

        var redondeado = Math.Round(valor, 2, MidpointRounding.AwayFromZero);
        if (redondeado <= 0)
            throw new ArgumentException("La cotización debe ser mayor a cero.", nameof(valor));

        Valor = redondeado;
    }
}
