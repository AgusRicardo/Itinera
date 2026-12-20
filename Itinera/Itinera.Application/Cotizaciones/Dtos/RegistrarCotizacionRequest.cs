using System.ComponentModel.DataAnnotations;

namespace Itinera.Application.Cotizaciones.Dtos;

public sealed class RegistrarCotizacionRequest
{
    [Required]
    public DateOnly Fecha { get; set; }

    /// <summary>Pesos por dólar.</summary>
    public decimal Valor { get; set; }
}
