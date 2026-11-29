using Itinera.Api.Services.Exportacion;
using Itinera.Application.Rendimiento.Dtos;
using Itinera.Application.Rendimiento.Interfaces;
using Itinera.Security.Application.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Itinera.Api.Controllers.Rendimiento;

[Authorize(Policy = Permisos.RendimientoVer)]
public sealed class RendimientoController(
    IRendimientoService rendimientoService,
    ExportadorExcel exportadorExcel) : ApiController
{
    private static readonly ColumnaExcel<RendimientoAgenteResponse>[] ColumnasExportacion =
    [
        new("Agente", agente => agente.Nombre),
        new("Abiertas", agente => agente.Abiertas),
        new("Aceptadas", agente => agente.Aceptadas),
        new("Rechazadas", agente => agente.Rechazadas),
        new("Canceladas", agente => agente.Canceladas),
        new("Conversión (%)", agente => agente.Conversion),
        new("Vendido", agente => agente.Vendido, ExportadorExcel.FormatoMoneda),
        new("Días hasta presentar", agente => agente.DiasPromedioPresentacion),
        new("Por cobrar", agente => agente.PorCobrar, ExportadorExcel.FormatoMoneda)
    ];

    [HttpGet]
    [ProducesResponseType(typeof(RendimientoEquipoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<RendimientoEquipoResponse>> Obtener([FromQuery] RendimientoEquipoRequest request)
        => Ok(await rendimientoService.ObtenerAsync(request));

    [HttpGet("exportar")]
    [Produces(ExportadorExcel.TipoContenido)]
    public async Task<IActionResult> Exportar([FromQuery] RendimientoEquipoRequest request)
    {
        var rendimiento = await rendimientoService.ObtenerAsync(request);
        var contenido = exportadorExcel.Generar("Rendimiento", ColumnasExportacion, rendimiento.Agentes);

        return File(contenido, ExportadorExcel.TipoContenido, ExportadorExcel.NombreArchivo("rendimiento-equipo"));
    }
}
