using Itinera.Domain.Common;

namespace Itinera.Application.Clientes.Dtos;

public class ClienteResponse
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public int? CategoriaIvaId { get; set; }
    public string? CategoriaIva { get; set; }
    public TipoDocumento? TipoDocumento { get; set; }
    public string? NumeroDocumento { get; set; }
    public bool Activo { get; set; }
    public int CantidadPropuestas { get; set; }
    public DateTime? UltimaGestion { get; set; }
}
