using Itinera.Api.Services.Exportacion;
using Itinera.Application.Auditoria.Dtos;
using Itinera.Application.Auditoria.Interfaces;
using Itinera.Security.Application.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Itinera.Api.Controllers.Auditoria;

[Authorize(Policy = Permisos.AuditoriaVer)]
public sealed class AuditoriaController(
    IConsultaAuditoriaService consultaAuditoriaService,
    ExportadorExcel exportadorExcel)
    : PaginadoController<RegistroAuditoriaResponse, ListarAuditoriaRequest>(consultaAuditoriaService)
{
    private static readonly TimeSpan HoraArgentina = TimeSpan.FromHours(-3);

    private static readonly ColumnaExcel<RegistroAuditoriaResponse>[] ColumnasExportacion =
    [
        new("Fecha y hora", registro => registro.Fecha.Add(HoraArgentina), ExportadorExcel.FormatoFechaHora),
        new("Usuario", registro => registro.Usuario),
        new("Acción", registro => registro.Accion),
        new("Elemento", registro => registro.Elemento),
        new("Detalle", registro => registro.Detalle)
    ];

    private readonly IConsultaAuditoriaService _consultaAuditoriaService = consultaAuditoriaService;

    [HttpGet("usuarios")]
    [ProducesResponseType(typeof(List<UsuarioAuditoriaResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<UsuarioAuditoriaResponse>>> ObtenerUsuarios()
        => Ok(await _consultaAuditoriaService.ObtenerUsuariosAsync());

    [HttpGet("exportar")]
    [Produces(ExportadorExcel.TipoContenido)]
    public async Task<IActionResult> Exportar([FromQuery] ListarAuditoriaRequest filtro)
    {
        var registros = await _consultaAuditoriaService.ObtenerFiltradosAsync(filtro);
        var contenido = exportadorExcel.Generar("Auditoría", ColumnasExportacion, registros);

        return File(contenido, ExportadorExcel.TipoContenido, ExportadorExcel.NombreArchivo("auditoria"));
    }
}
