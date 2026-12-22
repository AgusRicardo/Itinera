using Itinera.Application.Common.Paginacion;
using Itinera.Application.PuntosVenta.Dtos;
using Itinera.Application.PuntosVenta.Interfaces;
using Itinera.Security.Application.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Itinera.Api.Controllers.PuntosVenta;

[Authorize(Policy = Permisos.PuntosVentaVer)]
public sealed class PuntosVentaController(IPuntoVentaService servicio)
    : PaginadoController<PuntoVentaResponse, ListadoRequest>(servicio)
{
    [HttpGet]
    public async Task<ActionResult<List<PuntoVentaResponse>>> ObtenerTodos()
        => Ok(await servicio.ObtenerTodosAsync());

    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PuntoVentaResponse>> ObtenerPorId(int id)
        => Ok(await servicio.ObtenerPorIdAsync(id));

    [HttpPost]
    [Authorize(Policy = Permisos.PuntosVentaCrear)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<PuntoVentaResponse>> Crear(PuntoVentaRequest request)
    {
        var response = await servicio.CrearAsync(request);

        return CreatedAtAction(nameof(ObtenerPorId), new { id = response.Id }, response);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = Permisos.PuntosVentaModificar)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<PuntoVentaResponse>> Actualizar(int id, PuntoVentaRequest request)
        => Ok(await servicio.ActualizarAsync(id, request));

    [HttpDelete("{id:int}")]
    [Authorize(Policy = Permisos.PuntosVentaEliminar)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Eliminar(int id)
    {
        await servicio.EliminarAsync(id);
        return NoContent();
    }
}
