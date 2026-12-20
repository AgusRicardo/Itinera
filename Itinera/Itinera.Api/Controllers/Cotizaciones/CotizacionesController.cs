using Itinera.Application.Common.Paginacion;
using Itinera.Application.Cotizaciones.Dtos;
using Itinera.Application.Cotizaciones.Interfaces;
using Itinera.Security.Application.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Itinera.Api.Controllers.Cotizaciones;

[Authorize(Policy = Permisos.CotizacionesVer)]
public sealed class CotizacionesController(ICotizacionService cotizacionService)
    : PaginadoController<CotizacionResponse, ListadoRequest>(cotizacionService)
{
    private readonly ICotizacionService _cotizacionService = cotizacionService;

    /// <summary>Cotización que rige en una fecha (hoy, si no se indica). Sin contenido si no hay ninguna.</summary>
    [HttpGet("vigente")]
    [ProducesResponseType(typeof(CotizacionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult<CotizacionResponse>> ObtenerVigente([FromQuery] DateOnly? fecha)
        => await _cotizacionService.ObtenerVigenteAsync(fecha) is { } vigente ? Ok(vigente) : NoContent();

    [HttpPost]
    [Authorize(Policy = Permisos.CotizacionesRegistrar)]
    [ProducesResponseType(typeof(CotizacionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CotizacionResponse>> Registrar(RegistrarCotizacionRequest request)
        => Ok(await _cotizacionService.RegistrarAsync(request));
}
