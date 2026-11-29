using Itinera.Security.Application.Interfaces;
using Itinera.Security.Application.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Itinera.Api.Controllers.Seguridad;

public class AuthController(IAuthenticationService authenticationService) : ApiController
{
    private readonly IAuthenticationService _authenticationService = authenticationService;

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
    {
        var response = await _authenticationService.LoginAsync(request);
        return Ok(response);
    }

    [Authorize]
    [HttpGet("me")]
    public ActionResult<UsuarioInfoResponse> Me()
    {
        var info = _authenticationService.ObtenerInfoUsuario(User);
        return Ok(info);
    }

    [Authorize]
    [HttpPost("cambiar-password")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CambiarPassword(CambiarPasswordRequest request)
    {
        await _authenticationService.CambiarPasswordAsync(User, request);
        return NoContent();
    }

    [Authorize]
    [HttpPost("logout")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Logout()
    {
        await _authenticationService.CerrarSesionAsync(User);
        return NoContent();
    }
}
