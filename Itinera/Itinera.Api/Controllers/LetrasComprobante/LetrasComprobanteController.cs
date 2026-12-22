using Itinera.Application.Common.Paginacion;
using Itinera.Application.LetrasComprobante.Dtos;
using Itinera.Application.LetrasComprobante.Interfaces;
using Itinera.Security.Application.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Itinera.Api.Controllers.LetrasComprobante;

[Authorize(Policy = Permisos.LetrasComprobanteVer)]
public sealed class LetrasComprobanteController(IReglaLetraComprobanteService servicio)
    : PaginadoController<ReglaLetraComprobanteResponse, ListadoRequest>(servicio)
{
    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ReglaLetraComprobanteResponse>> ObtenerPorId(int id)
        => Ok(await servicio.ObtenerPorIdAsync(id));

    [HttpPost]
    [Authorize(Policy = Permisos.LetrasComprobanteCrear)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ReglaLetraComprobanteResponse>> Crear(ReglaLetraComprobanteRequest request)
    {
        var response = await servicio.CrearAsync(request);

        return CreatedAtAction(nameof(ObtenerPorId), new { id = response.Id }, response);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = Permisos.LetrasComprobanteModificar)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ReglaLetraComprobanteResponse>> Actualizar(int id, ReglaLetraComprobanteRequest request)
        => Ok(await servicio.ActualizarAsync(id, request));

    [HttpDelete("{id:int}")]
    [Authorize(Policy = Permisos.LetrasComprobanteEliminar)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Eliminar(int id)
    {
        await servicio.EliminarAsync(id);
        return NoContent();
    }
}
