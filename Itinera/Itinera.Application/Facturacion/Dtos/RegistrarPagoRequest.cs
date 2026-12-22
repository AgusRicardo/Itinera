using System.ComponentModel.DataAnnotations;
using Itinera.Domain.Facturacion;

namespace Itinera.Application.Facturacion.Dtos;

public sealed class RegistrarPagoRequest
{
    /// <summary>Lo que entrega el cliente, en la moneda indicada.</summary>
    public decimal Importe { get; set; }

    [EnumDataType(typeof(Moneda))]
    public Moneda Moneda { get; set; } = Moneda.USD;

    /// <summary>Cotización que vio el usuario. Si ya cambió, el pago se rechaza para que la revise.</summary>
    public decimal? Cotizacion { get; set; }

    [Required]
    public DateTime Fecha { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Elegí el medio de pago.")]
    public int MedioPagoId { get; set; }

    [MaxLength(200)]
    public string? Referencia { get; set; }
}
