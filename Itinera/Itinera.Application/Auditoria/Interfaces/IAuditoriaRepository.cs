using Itinera.Application.Auditoria.Dtos;
using Itinera.Application.Common.Interfaces;
using Itinera.Domain.Common;

namespace Itinera.Application.Auditoria.Interfaces;

/// <summary>Solo devuelve registros de la empresa del usuario.</summary>
public interface IAuditoriaRepository : IPaginadoRepository<RegistroAuditoria, ListarAuditoriaRequest>
{
    Task<List<UsuarioAuditoriaResponse>> GetUsuariosAsync();

    Task<Dictionary<Guid, string>> GetNombresDeUsuariosAsync(IReadOnlyCollection<Guid> ids);

    /// <summary>Nombre de cada elemento, por tipo e identificador. Omite los que ya no existen.</summary>
    Task<Dictionary<(string Entidad, string Id), string>> GetNombresDeElementosAsync(
        IReadOnlyCollection<RegistroAuditoria> registros);
}
