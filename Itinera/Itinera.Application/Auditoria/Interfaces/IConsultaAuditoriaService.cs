using Itinera.Application.Auditoria.Dtos;
using Itinera.Application.Common.Interfaces;

namespace Itinera.Application.Auditoria.Interfaces;

public interface IConsultaAuditoriaService
    : IPaginadoService<RegistroAuditoriaResponse, ListarAuditoriaRequest>,
        IExportableService<RegistroAuditoriaResponse, ListarAuditoriaRequest>
{
    Task<List<UsuarioAuditoriaResponse>> ObtenerUsuariosAsync();
}
