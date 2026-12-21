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
