using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Itinera.Security.Application.Common;
using Itinera.Security.Application.Dtos;
using Itinera.Security.Application.Interfaces;
using Itinera.Security.Domain;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using ClaimTypes = System.Security.Claims.ClaimTypes;

namespace Itinera.Security.Application.Services;

public class AuthenticationService : IAuthenticationService
{
    private readonly ISecurityRepository _repository;
    private readonly JwtSettings _jwtSettings;
    private readonly IRegistroAccesos _registroAccesos;

    public AuthenticationService(
        ISecurityRepository repository,
        IOptions<JwtSettings> jwtSettings,
        IRegistroAccesos registroAccesos)
    {
        _repository = repository;
        _registroAccesos = registroAccesos;
        _jwtSettings = jwtSettings.Value;
    }

    public async Task<LoginResponse> LoginAsync(LoginRequest request)
    {
        var usuario = await _repository.GetByEmailAsync(request.Email);

        if (usuario is null || !PasswordHasher.Verify(request.Password, usuario.PasswordHash))
            await RechazarAsync(request.Email, usuario?.Id, "Credenciales inválidas.");

        if (!usuario!.Activo)
            await RechazarAsync(request.Email, usuario.Id, "La cuenta está desactivada.");

        var roles = await _repository.GetRolesDeUsuarioAsync(usuario.Id);
        var rolesNombres = roles.Select(r => r.Nombre).ToList();
        var permisos = await _repository.GetPermisosDeUsuarioAsync(usuario.Id);
        var permisosCodigos = permisos.Select(p => p.Codigo).ToList();
        var empresa = await _repository.GetEmpresaDeUsuarioAsync(usuario.Id);
        var token = GenerarToken(usuario, rolesNombres, permisosCodigos);
        await _registroAccesos.RegistrarInicioAsync(usuario.Id, empresa?.EmpresaId);

        return new LoginResponse(
            token,
            usuario.Id,
            usuario.Nombre,
            usuario.Email,
            rolesNombres,
            permisosCodigos,
            empresa is { Activa: true } ? empresa.RazonSocial : string.Empty);
    }

    public Task CerrarSesionAsync(ClaimsPrincipal user)
        => _registroAccesos.RegistrarCierreAsync(ObtenerUsuarioId(user));

    public async Task CambiarPasswordAsync(ClaimsPrincipal user, CambiarPasswordRequest request)
    {
        var usuario = await _repository.GetByIdAsync(ObtenerUsuarioId(user))
            ?? throw new KeyNotFoundException("Usuario no encontrado.");

        if (!PasswordHasher.Verify(request.PasswordActual, usuario.PasswordHash))
            throw new InvalidOperationException("La contraseña actual no es correcta.");

        if (request.PasswordActual == request.PasswordNueva)
            throw new InvalidOperationException("La contraseña nueva debe ser distinta de la actual.");

        usuario.ActualizarPassword(PasswordHasher.Hash(request.PasswordNueva));
        await _repository.SaveAsync();
    }

    private async Task RechazarAsync(string email, Guid? usuarioId, string motivo)
    {
        await _registroAccesos.RegistrarInicioFallidoAsync(email, usuarioId, motivo);

        throw new UnauthorizedAccessException(motivo);
    }

    private static Guid ObtenerUsuarioId(ClaimsPrincipal user)
        => Guid.Parse(
            user.FindFirst(ClaimTypes.NameIdentifier)?.Value
            ?? user.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
            ?? throw new UnauthorizedAccessException("Token sin identificador de usuario."));

    private string GenerarToken(Usuario usuario, List<string> roles, List<string> permisos)
    {
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_jwtSettings.Key));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, usuario.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, usuario.Email),
            new(JwtRegisteredClaimNames.Name, usuario.Nombre),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        };

        claims.AddRange(roles.Select(rol =>
            new Claim(ClaimTypes.Role, rol)));

        claims.AddRange(permisos.Select(permiso =>
            new Claim(Permisos.ClaimType, permiso)));

        var token = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_jwtSettings.ExpireMinutes),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public UsuarioInfoResponse ObtenerInfoUsuario(ClaimsPrincipal user)
    {
        var usuarioId = ObtenerUsuarioId(user);

        var email = user.FindFirst(ClaimTypes.Email)?.Value
            ?? user.FindFirst(JwtRegisteredClaimNames.Email)?.Value
            ?? string.Empty;

        var nombre = user.FindFirst(ClaimTypes.Name)?.Value
            ?? user.FindFirst(JwtRegisteredClaimNames.Name)?.Value
            ?? string.Empty;

        var roles = user.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();
        var permisos = user.FindAll(Permisos.ClaimType).Select(c => c.Value).ToList();

        return new UsuarioInfoResponse(usuarioId, email, nombre, roles, permisos);
    }
}
