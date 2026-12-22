using System.ComponentModel.DataAnnotations;

namespace Itinera.Application.Facturacion.Dtos;

public sealed class CrearFacturaRequest
{
    [Range(1, int.MaxValue)]
    public int PropuestaId { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Elegí el punto de venta.")]
    public int PuntoVentaId { get; set; }

    [Required]
    public DateTime FechaVencimiento { get; set; }

    /// <summary>Cargos y descuentos que se aplican al costo del viaje. Puede ir vacío para facturar solo el viaje.</summary>
    [Required]
    public List<CrearDetalleFacturaRequest> Detalles { get; set; } = [];
}

public sealed class CrearDetalleFacturaRequest
{
    [Range(1, int.MaxValue)]
    public int ConceptoId { get; set; }

    public decimal Cantidad { get; set; }
}
