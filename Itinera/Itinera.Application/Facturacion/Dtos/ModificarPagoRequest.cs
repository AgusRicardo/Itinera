using System.ComponentModel.DataAnnotations;

namespace Itinera.Application.Facturacion.Dtos;

/// <summary>La moneda y la cotización del pago no cambian: el importe va en la moneda en que se registró.</summary>
public sealed class ModificarPagoRequest
{
    public decimal Importe { get; set; }

    [Required]
    public DateTime Fecha { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Elegí el medio de pago.")]
    public int MedioPagoId { get; set; }

    [MaxLength(200)]
    public string? Referencia { get; set; }
}
