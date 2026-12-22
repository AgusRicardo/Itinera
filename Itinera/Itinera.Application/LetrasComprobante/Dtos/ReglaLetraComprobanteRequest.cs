using System.ComponentModel.DataAnnotations;

namespace Itinera.Application.LetrasComprobante.Dtos;

public sealed class ReglaLetraComprobanteRequest
{
    [Required]
    [MaxLength(150)]
    public string Emisor { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string Receptor { get; set; } = string.Empty;

    [Required]
    [MaxLength(1)]
    public string Letra { get; set; } = string.Empty;
}
