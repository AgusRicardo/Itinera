using Itinera.Domain.Common;

namespace Itinera.Application.CategoriasIva.Dtos;

public sealed class CategoriaIvaResponse
{
    public int Id { get; set; }
    public int CodigoArca { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Abreviatura { get; set; } = string.Empty;
    public string LetraComprobante { get; set; } = string.Empty;
    public TipoDocumento TipoDocumento { get; set; }
}
