using Itinera.Application.Common.Paginacion;
using Itinera.Application.Actividades.Dtos;
using Itinera.Application.Actividades.Interfaces;
using Itinera.Security.Application.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Itinera.Api.Controllers.Actividades;

[Authorize(Policy = Permisos.CatalogosOperativosVer)]
public class ActividadesController(IActividadService actividadService)
    : PaginadoController<ActividadResponse, ListarActividadesRequest>(actividadService)
{
    private readonly IActividadService _actividadService = actividadService;

    [HttpPost]
    [Authorize(Policy = Permisos.ActividadesCrear)]
    [ProducesResponseType(typeof(ActividadResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ActividadResponse>> Crear(CrearActividadRequest request)
    {
        var response = await _actividadService.CrearAsync(request);

        return CreatedAtAction(
            nameof(ObtenerPorId),
            new { id = response.Id },
            response);
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<ActividadResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ActividadResponse>>> ObtenerTodos()
    {
        var response = await _actividadService.ObtenerTodosAsync();

        return Ok(response);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ActividadResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ActividadResponse>> ObtenerPorId(int id)
    {
        var response = await _actividadService.ObtenerPorIdAsync(id);

        return Ok(response);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = Permisos.ActividadesModificar)]
    [ProducesResponseType(typeof(ActividadResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ActividadResponse>> Actualizar(int id, ActualizarActividadRequest request)
    {
        var response = await _actividadService.ActualizarAsync(id, request);

        return Ok(response);
    }

    /// <summary>Deshabilitar no es una baja: sigue en el catálogo y se puede volver a habilitar.</summary>
    [HttpPost("{id:int}/deshabilitar")]
    [Authorize(Policy = Permisos.ActividadesModificar)]
    [ProducesResponseType(typeof(ActividadResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ActividadResponse>> Deshabilitar(int id)
        => Ok(await _actividadService.HabilitarAsync(id, false));

    [HttpPost("{id:int}/habilitar")]
    [Authorize(Policy = Permisos.ActividadesModificar)]
    [ProducesResponseType(typeof(ActividadResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ActividadResponse>> Habilitar(int id)
        => Ok(await _actividadService.HabilitarAsync(id, true));

    [HttpDelete("{id:int}")]
    [Authorize(Policy = Permisos.ActividadesEliminar)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Eliminar(int id)
    {
        await _actividadService.EliminarAsync(id);

        return NoContent();
    }
}
