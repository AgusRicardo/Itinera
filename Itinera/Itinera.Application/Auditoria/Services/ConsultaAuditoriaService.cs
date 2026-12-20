using Itinera.Application.Auditoria.Dtos;
using Itinera.Application.Auditoria.Interfaces;
using Itinera.Application.Common.Paginacion;
using Itinera.Domain.Common;

namespace Itinera.Application.Auditoria.Services;

public sealed class ConsultaAuditoriaService(IAuditoriaRepository repositorio) : IConsultaAuditoriaService
{
    private const int MaximoExportacion = 5000;

    public async Task<Pagina<RegistroAuditoriaResponse>> ObtenerPaginaAsync(ListarAuditoriaRequest filtro)
    {
        var pagina = await repositorio.GetPaginaAsync(filtro);
        var elementos = await ConvertirAsync(pagina.Elementos);

        return pagina.Convertir(_ => elementos);
    }

    public async Task<List<RegistroAuditoriaResponse>> ObtenerFiltradosAsync(ListarAuditoriaRequest filtro)
        => await ConvertirAsync(await repositorio.GetFiltradosAsync(filtro, MaximoExportacion));

    public Task<List<UsuarioAuditoriaResponse>> ObtenerUsuariosAsync() => repositorio.GetUsuariosAsync();

    private async Task<List<RegistroAuditoriaResponse>> ConvertirAsync(List<RegistroAuditoria> registros)
    {
        var usuarios = await repositorio.GetNombresDeUsuariosAsync(
            registros.Select(registro => registro.UsuarioId).OfType<Guid>().Distinct().ToList());
        var elementos = await repositorio.GetNombresDeElementosAsync(registros);

        return registros
            .Select(registro => new RegistroAuditoriaResponse
            {
                Id = registro.Id,
                Fecha = registro.Fecha,
                Usuario = registro.UsuarioId is Guid id
                    ? usuarios.GetValueOrDefault(id, "Usuario eliminado")
                    : "Sin identificar",
                Accion = CatalogoAuditoria.DescribirAccion(registro.Accion),
                Entidad = registro.Entidad,
                EntidadId = registro.EntidadId,
                Elemento = DescribirElemento(registro, elementos),
                Detalle = registro.Detalle ?? string.Empty
            })
            .ToList();
    }

    private static string DescribirElemento(
        RegistroAuditoria registro,
        Dictionary<(string Entidad, string Id), string> elementos)
    {
        var entidad = CatalogoAuditoria.DescribirEntidad(registro.Entidad);

        if (elementos.TryGetValue((registro.Entidad, registro.EntidadId), out var nombre))
            return $"{entidad} {nombre}";

        return int.TryParse(registro.EntidadId, out var numero) ? $"{entidad} #{numero}" : entidad;
    }
}
