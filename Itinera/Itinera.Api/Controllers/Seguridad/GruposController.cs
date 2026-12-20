using Itinera.Security.Application.Common;
using Itinera.Security.Application.Dtos;
using Itinera.Security.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Itinera.Api.Controllers.Seguridad;

[Authorize(Policy = Permisos.PlataformaGruposVer)]
public class GruposController(IGrupoAdminService grupoAdminService) : ApiController
{
    private readonly IGrupoAdminService _grupoAdminService = grupoAdminService;

    [HttpGet]
    [ProducesResponseType(typeof(List<GrupoAdminResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<GrupoAdminResponse>>> ObtenerTodos()
    {
        var response = await _grupoAdminService.ObtenerTodosAsync();

        return Ok(response);
    }

    [HttpPost]
    [Authorize(Policy = Permisos.PlataformaGruposCrear)]
    [ProducesResponseType(typeof(GrupoAdminResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<GrupoAdminResponse>> Crear(CrearGrupoRequest request)
    {
        var response = await _grupoAdminService.CrearAsync(request);

        return CreatedAtAction(nameof(ObtenerTodos), response);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Policy = Permisos.PlataformaGruposModificar)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Renombrar(Guid id, RenombrarGrupoRequest request)
    {
        await _grupoAdminService.RenombrarAsync(id, request);

        return NoContent();
    }

    [HttpPost("{id:guid}/miembros")]
    [Authorize(Policy = Permisos.PlataformaGruposAgregarMiembro)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AgregarMiembro(Guid id, AgregarMiembroRequest request)
    {
        await _grupoAdminService.AgregarMiembroAsync(id, request.MiembroId);

        return NoContent();
    }

    [HttpDelete("{id:guid}/miembros/{miembroId:guid}")]
    [Authorize(Policy = Permisos.PlataformaGruposQuitarMiembro)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> QuitarMiembro(Guid id, Guid miembroId)
    {
        await _grupoAdminService.QuitarMiembroAsync(id, miembroId);

        return NoContent();
    }

    [HttpPost("{id:guid}/roles")]
    [Authorize(Policy = Permisos.PlataformaGruposAsignarRol)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AsignarRol(Guid id, AsignarRolRequest request)
    {
        await _grupoAdminService.AsignarRolAsync(id, request.RolId);

        return NoContent();
    }

    [HttpDelete("{id:guid}/roles/{rolId:int}")]
    [Authorize(Policy = Permisos.PlataformaGruposQuitarRol)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> QuitarRol(Guid id, int rolId)
    {
        await _grupoAdminService.QuitarRolAsync(id, rolId);

        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = Permisos.PlataformaEliminarGrupos)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Eliminar(Guid id)
    {
        await _grupoAdminService.EliminarAsync(id);

        return NoContent();
    }
}
