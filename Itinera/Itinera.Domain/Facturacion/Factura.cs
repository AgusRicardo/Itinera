using Itinera.Domain.Common;
using Itinera.Domain.Propuestas;

namespace Itinera.Domain.Facturacion;

public class Factura
{
    public int Id { get; private set; }
    public string Numero { get; private set; }
    public DateTime FechaEmision { get; private set; }
    public DateTime FechaVencimiento { get; private set; }
    public decimal ImporteTotal { get; private set; }
    public decimal SaldoPendiente { get; private set; }

    /// <summary>Pesos por dólar al emitirla, para informar el equivalente. Vacía si no había cotización.</summary>
    public decimal? CotizacionEmision { get; private set; }
    public EstadoFactura Estado => (EstadoFactura)EstadoFacturaId;
    public int EstadoFacturaId { get; private set; }
    public int EmpresaId { get; private set; }
    public int PropuestaId { get; private set; }
    public Propuesta Propuesta { get; private set; }
    public EstadoFacturaCatalogo EstadoFacturaCatalogo { get; private set; }

    /// <summary>Vacíos en las facturas emitidas antes de numerar por punto de venta y letra.</summary>
    public int? PuntoVentaId { get; private set; }
    public PuntoVenta? PuntoVenta { get; private set; }
    public string? Letra { get; private set; }
    public int? NumeroComprobante { get; private set; }
    public string? CondicionIvaEmisor { get; private set; }
    public string? CategoriaIvaReceptor { get; private set; }
    public TipoDocumento? TipoDocumentoReceptor { get; private set; }
    public string? DocumentoReceptor { get; private set; }
    public List<DetalleFactura> Detalles { get; private set; } = new();
    public List<Pago> Pagos { get; private set; } = new();

    private Factura()
    {
    }

    public Factura(string numero, DateTime fechaVencimiento, Propuesta propuesta)
    {
        if (string.IsNullOrWhiteSpace(numero))
            throw new ArgumentException("El número de factura es obligatorio.", nameof(numero));
        if (fechaVencimiento.Date < FechaComercial.Hoy())
            throw new ArgumentException(
                "La fecha de vencimiento no puede ser anterior a la fecha de emisión.",
                nameof(fechaVencimiento));

        Numero = numero;
        FechaEmision = DateTime.UtcNow;
        FechaVencimiento = fechaVencimiento;
        Propuesta = propuesta ?? throw new ArgumentNullException(nameof(propuesta));
        EmpresaId = propuesta.EmpresaId;
        PropuestaId = propuesta.Id;
        CambiarEstado(EstadoFactura.Pendiente);
    }

    /// <summary>Como lo pide la agencia: FACT, la letra, el punto de venta y el número (FACT C 00004-000001).</summary>
    public static string FormatearNumero(string letra, int puntoVenta, int numero)
        => $"FACT {letra} {puntoVenta:00000}-{numero:000000}";

    /// <summary>El comprobante que le asigna el punto de venta, con la letra que corresponde al cliente.</summary>
    public void AsignarComprobante(PuntoVenta puntoVenta, string letra, int numero, DatosFiscalesFactura datosFiscales)
    {
        ArgumentNullException.ThrowIfNull(puntoVenta);
        ArgumentNullException.ThrowIfNull(datosFiscales);
        if (puntoVenta.EmpresaId != EmpresaId)
            throw new ArgumentException("El punto de venta es de otra agencia.", nameof(puntoVenta));
        if (!ReglaLetraComprobante.LetrasValidas.Contains(letra))
            throw new ArgumentException($"La letra {letra} no es válida.", nameof(letra));
        if (numero <= 0)
            throw new ArgumentOutOfRangeException(nameof(numero));

        PuntoVenta = puntoVenta;
        PuntoVentaId = puntoVenta.Id;
        Letra = letra;
        NumeroComprobante = numero;
        Numero = FormatearNumero(letra, puntoVenta.Numero, numero);
        CondicionIvaEmisor = datosFiscales.CondicionIvaEmisor;
        CategoriaIvaReceptor = datosFiscales.CategoriaIvaReceptor;
        TipoDocumentoReceptor = datosFiscales.TipoDocumentoReceptor;
        DocumentoReceptor = datosFiscales.DocumentoReceptor;
    }

    public void AgregarDetalle(DetalleFactura detalle)
    {
        if (Estado is EstadoFactura.Anulada or EstadoFactura.Pagada)
            throw new InvalidOperationException("La factura no admite nuevos detalles en su estado actual.");

        detalle.Ubicar(Detalles.Count + 1);
        Detalles.Add(detalle);
        CalcularTotal();
    }

    public void InformarCotizacion(Cotizacion cotizacion) => CotizacionEmision = cotizacion.Valor;

    public void RegistrarPago(Pago pago)
    {
        if (Estado is EstadoFactura.Anulada or EstadoFactura.Pagada)
            throw new InvalidOperationException("La factura no admite nuevos pagos en su estado actual.");

        if (pago.Importe > SaldoPendiente)
            throw new InvalidOperationException(
                "El importe del pago supera el saldo pendiente.");

        Pagos.Add(pago);
        SaldoPendiente -= pago.Importe;
        CambiarEstado(SaldoPendiente == 0
            ? EstadoFactura.Pagada
            : EstadoFactura.ParcialmentePagada);
    }

    /// <summary>Corrige un pago ya registrado y recalcula el saldo y el estado.</summary>
    public void ModificarPago(
        Pago pago,
        decimal importeRecibido,
        DateTime fecha,
        MedioPago medioPago,
        string? referencia)
    {
        if (Estado == EstadoFactura.Anulada)
            throw new InvalidOperationException("No se pueden modificar los pagos de una factura anulada.");
        if (!Pagos.Contains(pago))
            throw new ArgumentException("El pago no pertenece a esta factura.", nameof(pago));

        var saldo = SaldoPendiente + pago.Importe - pago.DolaresPor(importeRecibido);
        if (saldo < 0)
            throw new InvalidOperationException("El importe del pago supera el saldo pendiente.");

        pago.Modificar(importeRecibido, fecha, medioPago, referencia);
        SaldoPendiente = saldo;
        CambiarEstado(SaldoPendiente == 0
            ? EstadoFactura.Pagada
            : EstadoFactura.ParcialmentePagada);
    }

    public void Anular()
    {
        if (Estado == EstadoFactura.Anulada)
            throw new InvalidOperationException("La factura ya se encuentra anulada.");

        if (Pagos.Count > 0)
            throw new InvalidOperationException("No se puede anular una factura con pagos registrados.");

        if (Estado == EstadoFactura.Pagada)
            throw new InvalidOperationException("No se puede anular una factura pagada.");

        SaldoPendiente = 0;
        CambiarEstado(EstadoFactura.Anulada);
    }

    private void CalcularTotal()
    {
        ImporteTotal = Detalles.Sum(detalle => detalle.SubTotal);
        SaldoPendiente = ImporteTotal - Pagos.Sum(pago => pago.Importe);
    }

    private void CambiarEstado(EstadoFactura estado)
    {
        EstadoFacturaId = (int)estado;
    }
}
