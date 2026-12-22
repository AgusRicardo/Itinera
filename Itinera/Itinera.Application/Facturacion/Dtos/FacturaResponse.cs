using Itinera.Domain.Common;
using Itinera.Domain.Facturacion;

namespace Itinera.Application.Facturacion.Dtos;

public sealed class FacturaResponse
{
    public int Id { get; set; }
    public string Numero { get; set; } = string.Empty;
    public DateTime FechaEmision { get; set; }
    public DateTime FechaVencimiento { get; set; }
    public decimal ImporteTotal { get; set; }
    public decimal SaldoPendiente { get; set; }
    public decimal? CotizacionEmision { get; set; }
    public string Estado { get; set; } = string.Empty;
    public int PropuestaId { get; set; }
    public int EmpresaId { get; set; }
    public string EmpresaNombre { get; set; } = string.Empty;
    public string EmpresaCuit { get; set; } = string.Empty;
    public string EmpresaTelefono { get; set; } = string.Empty;
    public string EmpresaCondicionIva { get; set; } = string.Empty;
    public string ClienteNombre { get; set; } = string.Empty;
    public string? ClienteCategoriaIva { get; set; }
    public TipoDocumento? ClienteTipoDocumento { get; set; }
    public string? ClienteDocumento { get; set; }
    public string ClienteEmail { get; set; } = string.Empty;

    /// <summary>Vacíos en las facturas anteriores a la numeración por punto de venta.</summary>
    public string? Letra { get; set; }
    public int? PuntoVenta { get; set; }
    public int? NumeroComprobante { get; set; }
    public List<DetalleFacturaResponse> Detalles { get; set; } = [];
    public List<PagoResponse> Pagos { get; set; } = [];
}

public sealed class DetalleFacturaResponse
{
    public int Id { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public decimal Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal? Porcentaje { get; set; }
    public decimal SubTotal { get; set; }
    public bool EsDescuento { get; set; }

    /// <summary>Destino de la actividad. Vacío en los conceptos.</summary>
    public string? Grupo { get; set; }
}

public sealed class PagoResponse
{
    public int Id { get; set; }
    public DateTime Fecha { get; set; }
    public decimal Importe { get; set; }
    public Moneda Moneda { get; set; }
    public decimal ImporteRecibido { get; set; }
    public decimal? CotizacionAplicada { get; set; }
    public int MedioPagoId { get; set; }
    public string MedioPago { get; set; } = string.Empty;
    public string? Referencia { get; set; }
    public string? RegistradoPor { get; set; }
}
