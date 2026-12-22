using System.ComponentModel.DataAnnotations;
using Itinera.Domain.Common;

namespace Itinera.Application.CategoriasIva.Dtos;

public sealed class CategoriaIvaRequest
{
    [Range(1, 999, ErrorMessage = "El código de ARCA va de 1 a 999.")]
    public int CodigoArca { get; set; }

    [Required]
    [MaxLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string Abreviatura { get; set; } = string.Empty;

    [Required]
    [MaxLength(1)]
    public string LetraComprobante { get; set; } = string.Empty;

    [EnumDataType(typeof(TipoDocumento))]
    public TipoDocumento TipoDocumento { get; set; } = TipoDocumento.Cuit;
}
