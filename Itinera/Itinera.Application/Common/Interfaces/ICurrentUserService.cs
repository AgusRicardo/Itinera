namespace Itinera.Application.Common.Interfaces;

public interface ICurrentUserService
{
    Guid? UsuarioId { get; }
    string? Nombre { get; }
    bool TienePermiso(string codigoPermiso);
}
