using Itinera.Security.Application.Common;
using Itinera.Security.Application.Dtos;
using Itinera.Security.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Itinera.Api.Controllers.Seguridad;

[Authorize(Policy = Permisos.PlataformaRolesVer)]
public class RolesController(IRolAdminService rolAdminService) : ApiController
{
    private readonly IRolAdminService _rolAdminService = rolAdminService;

    [HttpGet]
    [ProducesResponseType(typeof(List<RolAdminResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<RolAdminResponse>>> ObtenerTodos()
    {
        var response = await _rolAdminService.ObtenerTodosAsync();

        return Ok(response);
    }

    [HttpGet("permisos")]
    [ProducesResponseType(typeof(List<PermisoAdminResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<PermisoAdminResponse>>> ObtenerPermisos()
    {
        var response = await _rolAdminService.ObtenerPermisosAsync(User);

        return Ok(response);
    }

    [HttpPost]
    [Authorize(Policy = Permisos.PlataformaRolesCrear)]
    [ProducesResponseType(typeof(RolAdminResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<RolAdminResponse>> Crear(CrearRolRequest request)
    {
        var response = await _rolAdminService.CrearAsync(request, User);

        return CreatedAtAction(nameof(ObtenerTodos), response);
    }

    [HttpPost("{id:int}/permisos")]
    [Authorize(Policy = Permisos.PlataformaRolesAsignarPermiso)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AsignarPermiso(int id, AsignarPermisoRequest request)
    {
        await _rolAdminService.AsignarPermisoAsync(id, request.PermisoId, User);

        return NoContent();
    }

    [HttpDelete("{id:int}/permisos/{permisoId:int}")]
    [Authorize(Policy = Permisos.PlataformaRolesQuitarPermiso)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> QuitarPermiso(int id, int permisoId)
    {
        await _rolAdminService.QuitarPermisoAsync(id, permisoId, User);

        return NoContent();
    }
}
