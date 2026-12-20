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
    public string MedioPago { get; private set; }
    public int FacturaId { get; private set; }
    public Factura Factura { get; private set; }

    private Pago()
    {
    }

    public Pago(decimal importe, DateTime fecha, string medioPago)
    {
        if (importe <= 0)
            throw new ArgumentOutOfRangeException(nameof(importe));
        if (string.IsNullOrWhiteSpace(medioPago))
            throw new ArgumentException("El medio de pago es obligatorio.", nameof(medioPago));
        if (fecha > DateTime.UtcNow)
            throw new ArgumentException(
                "La fecha de pago no puede ser futura.",
                nameof(fecha));

        Importe = importe;
        ImporteRecibido = importe;
        Fecha = fecha;
        MedioPago = medioPago;
    }

    /// <summary>
    /// Guarda una copia de la cotización: si después se corrige, los pagos ya registrados no cambian.
    /// </summary>
    public static Pago EnPesos(decimal pesos, Cotizacion cotizacion, DateTime fecha, string medioPago)
    {
        ArgumentNullException.ThrowIfNull(cotizacion);

        var dolares = cotizacion.ConvertirADolares(pesos);
        if (dolares <= 0)
            throw new ArgumentException("El importe en pesos no alcanza a un centavo de dólar.", nameof(pesos));

        return new Pago(dolares, fecha, medioPago)
        {
            Moneda = Moneda.ARS,
            ImporteRecibido = pesos,
            CotizacionAplicada = cotizacion.Valor
        };
    }
}
