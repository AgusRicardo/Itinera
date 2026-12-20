using Itinera.Security.Application.Common;
using Itinera.Security.Application.Dtos;
using Itinera.Security.Application.Interfaces;
using Itinera.Application.Common.Interfaces;
using Itinera.Application.Common.Paginacion;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Itinera.Api.Controllers.Seguridad;

[Authorize(Policy = Permisos.PlataformaUsuariosVer)]
public class UsuariosController(
    IUsuarioAdminService usuarioAdminService,
    IPaginadoService<UsuarioAdminResponse, ListadoActivableRequest> usuarioPaginadoService,
    ICurrentUserService currentUserService)
    : PaginadoController<UsuarioAdminResponse, ListadoActivableRequest>(usuarioPaginadoService)
{
    private readonly IUsuarioAdminService _usuarioAdminService = usuarioAdminService;
    private readonly ICurrentUserService _currentUserService = currentUserService;

    [HttpGet("buscar")]
    [ProducesResponseType(typeof(List<UsuarioAdminResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<UsuarioAdminResponse>>> Buscar(
        [FromQuery] string texto)
    {
        if (texto.Trim().Length < 3)
            return Ok(new List<UsuarioAdminResponse>());

        var response = await _usuarioAdminService.BuscarAsync(texto);
        return Ok(response);
    }

    [HttpPost("{id:guid}/roles")]
    [Authorize(Policy = Permisos.PlataformaUsuariosAsignarRol)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AsignarRol(Guid id, AsignarRolRequest request)
    {
        await _usuarioAdminService.AsignarRolAsync(id, request.RolId);

        return NoContent();
    }

    [HttpDelete("{id:guid}/roles/{rolId:int}")]
    [Authorize(Policy = Permisos.PlataformaUsuariosQuitarRol)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> QuitarRol(Guid id, int rolId)
    {
        await _usuarioAdminService.QuitarRolAsync(id, rolId);

        return NoContent();
    }

    [HttpPost("{id:guid}/password")]
    [Authorize(Policy = Permisos.PlataformaUsuariosRestablecerClave)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RestablecerPassword(Guid id, RestablecerPasswordRequest request)
    {
        await _usuarioAdminService.RestablecerPasswordAsync(id, request);

        return NoContent();
    }

    [HttpPost("{id:guid}/activar")]
    [Authorize(Policy = Permisos.PlataformaUsuariosActivar)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Activar(Guid id)
    {
        await _usuarioAdminService.ActivarAsync(id);

        return NoContent();
    }

    [HttpPost("{id:guid}/desactivar")]
    [Authorize(Policy = Permisos.PlataformaUsuariosDesactivar)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Desactivar(Guid id)
    {
        if (_currentUserService.UsuarioId == id)
            throw new InvalidOperationException(
                "No se puede desactivar el usuario actualmente autenticado.");

        await _usuarioAdminService.DesactivarAsync(id);

        return NoContent();
    }
}
