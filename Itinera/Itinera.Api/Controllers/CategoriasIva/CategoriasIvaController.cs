using Itinera.Application.Common.Paginacion;
using Itinera.Application.CategoriasIva.Dtos;
using Itinera.Application.CategoriasIva.Interfaces;
using Itinera.Security.Application.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Itinera.Api.Controllers.CategoriasIva;

[Authorize(Policy = Permisos.CategoriasIvaVer)]
public sealed class CategoriasIvaController(ICategoriaIvaService servicio)
    : PaginadoController<CategoriaIvaResponse, ListadoRequest>(servicio)
{
    [HttpGet]
    public async Task<ActionResult<List<CategoriaIvaResponse>>> ObtenerTodas()
        => Ok(await servicio.ObtenerTodasAsync());

    [HttpGet("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<CategoriaIvaResponse>> ObtenerPorId(int id)
        => Ok(await servicio.ObtenerPorIdAsync(id));

    [HttpPost]
    [Authorize(Policy = Permisos.CategoriasIvaCrear)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CategoriaIvaResponse>> Crear(CategoriaIvaRequest request)
    {
        var response = await servicio.CrearAsync(request);

        return CreatedAtAction(nameof(ObtenerPorId), new { id = response.Id }, response);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = Permisos.CategoriasIvaModificar)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<CategoriaIvaResponse>> Actualizar(int id, CategoriaIvaRequest request)
        => Ok(await servicio.ActualizarAsync(id, request));

    [HttpDelete("{id:int}")]
    [Authorize(Policy = Permisos.CategoriasIvaEliminar)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Eliminar(int id)
    {
        await servicio.EliminarAsync(id);
        return NoContent();
    }
}
