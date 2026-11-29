using Itinera.Security.Application.Dtos;
using Itinera.Security.Domain;

namespace Itinera.Security.Application.Interfaces;

public interface IUsuarioAdminService
{
    Task<List<UsuarioAdminResponse>> ConvertirAsync(List<Usuario> usuarios);
    Task<List<UsuarioAdminResponse>> BuscarAsync(string texto);
    Task AsignarRolAsync(Guid usuarioId, int rolId);
    Task QuitarRolAsync(Guid usuarioId, int rolId);
    Task ActivarAsync(Guid usuarioId);
    Task DesactivarAsync(Guid usuarioId);
    Task RestablecerPasswordAsync(Guid usuarioId, RestablecerPasswordRequest request);
}
