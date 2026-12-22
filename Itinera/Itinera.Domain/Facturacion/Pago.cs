namespace Itinera.Domain.Facturacion;

public class Pago
{
    public int Id { get; private set; }
    public DateTime Fecha { get; private set; }

    /// <summary>Importe en dólares que se descuenta del saldo de la factura.</summary>
    public decimal Importe { get; private set; }
    public Moneda Moneda { get; private set; } = Moneda.USD;

    /// <summary>Lo que entregó el cliente, en la moneda del pago.</summary>
    public decimal ImporteRecibido { get; private set; }

    /// <summary>Pesos por dólar que se usaron para convertir. Vacía si se pagó en dólares.</summary>
    public decimal? CotizacionAplicada { get; private set; }
    public int MedioPagoId { get; private set; }
    public MedioPago MedioPago { get; private set; }

    /// <summary>Detalle libre del pago: banco, número de operación, quién lo entregó.</summary>
    public string? Referencia { get; private set; }

    /// <summary>
    /// Nombre de quien lo registró. Se guarda como texto porque los usuarios pertenecen al módulo de seguridad.
    /// </summary>
    public string? RegistradoPor { get; private set; }
    public int FacturaId { get; private set; }
    public Factura Factura { get; private set; }

    private Pago()
    {
    }

    public Pago(
        decimal importe,
        DateTime fecha,
        MedioPago medioPago,
        string? referencia = null,
        string? registradoPor = null)
    {
        if (importe <= 0)
            throw new ArgumentOutOfRangeException(nameof(importe));

        Importe = importe;
        ImporteRecibido = importe;
        AsignarDatos(fecha, medioPago, referencia);
        RegistradoPor = string.IsNullOrWhiteSpace(registradoPor) ? null : registradoPor.Trim();
    }

    /// <summary>
    /// Guarda una copia de la cotización: si después se corrige, los pagos ya registrados no cambian.
    /// </summary>
    public static Pago EnPesos(
        decimal pesos,
        Cotizacion cotizacion,
        DateTime fecha,
        MedioPago medioPago,
        string? referencia = null,
        string? registradoPor = null)
    {
        ArgumentNullException.ThrowIfNull(cotizacion);

        return new Pago(ConvertirADolares(pesos, cotizacion.Valor), fecha, medioPago, referencia, registradoPor)
        {
            Moneda = Moneda.ARS,
            ImporteRecibido = pesos,
            CotizacionAplicada = cotizacion.Valor
        };
    }

    /// <summary>Cuántos dólares descontaría del saldo si el cliente hubiera entregado este importe.</summary>
    public decimal DolaresPor(decimal importeRecibido)
    {
        if (importeRecibido <= 0)
            throw new ArgumentException("El importe del pago debe ser mayor a cero.", nameof(importeRecibido));

        return CotizacionAplicada is decimal cotizacion
            ? ConvertirADolares(importeRecibido, cotizacion)
            : importeRecibido;
    }

    /// <summary>Lo usa la factura, que recalcula su saldo. La moneda y la cotización del pago no cambian.</summary>
    internal void Modificar(decimal importeRecibido, DateTime fecha, MedioPago medioPago, string? referencia)
    {
        var importe = DolaresPor(importeRecibido);
        AsignarDatos(fecha, medioPago, referencia);
        Importe = importe;
        ImporteRecibido = importeRecibido;
    }

    private void AsignarDatos(DateTime fecha, MedioPago medioPago, string? referencia)
    {
        ArgumentNullException.ThrowIfNull(medioPago);
        if (fecha > DateTime.UtcNow)
            throw new ArgumentException("La fecha de pago no puede ser futura.", nameof(fecha));

        Fecha = fecha;
        MedioPago = medioPago;
        MedioPagoId = medioPago.Id;
        Referencia = string.IsNullOrWhiteSpace(referencia) ? null : referencia.Trim();
    }

    private static decimal ConvertirADolares(decimal pesos, decimal cotizacion)
    {
        var dolares = Math.Round(pesos / cotizacion, 2, MidpointRounding.AwayFromZero);
        if (dolares <= 0)
            throw new ArgumentException("El importe en pesos no alcanza a un centavo de dólar.", nameof(pesos));

        return dolares;
    }
}
