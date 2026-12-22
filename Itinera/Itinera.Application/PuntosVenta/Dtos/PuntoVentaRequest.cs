using System.ComponentModel.DataAnnotations;
using Itinera.Domain.Facturacion;

namespace Itinera.Application.PuntosVenta.Dtos;

public sealed class PuntoVentaRequest
{
    [Range(1, PuntoVenta.NumeroMaximo, ErrorMessage = "El número de punto de venta va de 1 a 99999.")]
    public int Numero { get; set; }

    [Required]
    [MaxLength(100)]
    public string Sistema { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string Domicilio { get; set; } = string.Empty;

    [MaxLength(150)]
    public string? NombreFantasia { get; set; }

    [Required]
    [MaxLength(200)]
    public string Actividad { get; set; } = string.Empty;
}
