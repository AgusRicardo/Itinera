using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Itinera.Security.Application.Common;
using Itinera.Security.Application.Dtos;
using Itinera.Security.Application.Interfaces;
using Itinera.Security.Application.Services;
using Itinera.Security.Domain;
using Microsoft.Extensions.Options;
using Xunit;

namespace Itinera.UnitTests.Seguridad;

public sealed class AccesosYPasswordTests
{
    private const string Clave = "Clave123!";
    private readonly Usuario _usuario = new("Ana Pérez", "ana@itinera.test", PasswordHasher.Hash(Clave));
    private readonly RegistroAccesosFalso _registro = new();
    private readonly AuthenticationService _servicio;

    public AccesosYPasswordTests()
    {
        _servicio = new AuthenticationService(
            new SecurityRepositoryFalso(_usuario),
            Options.Create(new JwtSettings
            {
                Key = "clave-de-pruebas-de-al-menos-32-caracteres",
                Issuer = "Itinera",
                Audience = "ItineraApi",
                ExpireMinutes = 60
            }),
            _registro);
    }

    [Fact]
    public async Task Login_correcto_registra_el_inicio_de_sesion()
    {
        await _servicio.LoginAsync(new LoginRequest(_usuario.Email, Clave));

        Assert.Equal([$"Inicio {_usuario.Id}"], _registro.Registros);
    }

    [Fact]
    public async Task Login_con_clave_incorrecta_registra_el_intento_fallido()
    {
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => _servicio.LoginAsync(new LoginRequest(_usuario.Email, "otra-clave")));

        Assert.Equal([$"Fallido {_usuario.Email} Credenciales inválidas."], _registro.Registros);
    }

    [Fact]
    public async Task Login_de_cuenta_desactivada_registra_el_intento_fallido()
    {
        _usuario.Desactivar();

        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => _servicio.LoginAsync(new LoginRequest(_usuario.Email, Clave)));

        Assert.Contains("La cuenta está desactivada.", Assert.Single(_registro.Registros));
    }

    [Fact]
    public async Task Cerrar_sesion_registra_el_cierre()
    {
        await _servicio.CerrarSesionAsync(Logueado());

        Assert.Equal([$"Cierre {_usuario.Id}"], _registro.Registros);
    }

    [Fact]
    public async Task Cambiar_password_exige_la_actual_correcta()
    {
        var error = await Assert.ThrowsAsync<InvalidOperationException>(() => _servicio.CambiarPasswordAsync(
            Logueado(),
            new CambiarPasswordRequest { PasswordActual = "equivocada", PasswordNueva = "NuevaClave1" }));

        Assert.Equal("La contraseña actual no es correcta.", error.Message);
        Assert.True(PasswordHasher.Verify(Clave, _usuario.PasswordHash));
    }

    [Fact]
    public async Task Cambiar_password_rechaza_repetir_la_actual()
    {
        await Assert.ThrowsAsync<InvalidOperationException>(() => _servicio.CambiarPasswordAsync(
            Logueado(),
            new CambiarPasswordRequest { PasswordActual = Clave, PasswordNueva = Clave }));
    }

    [Fact]
    public async Task Cambiar_password_guarda_la_nueva()
    {
        await _servicio.CambiarPasswordAsync(
            Logueado(),
            new CambiarPasswordRequest { PasswordActual = Clave, PasswordNueva = "NuevaClave1" });

        Assert.True(PasswordHasher.Verify("NuevaClave1", _usuario.PasswordHash));
        Assert.False(PasswordHasher.Verify(Clave, _usuario.PasswordHash));
    }

    [Fact]
    public async Task El_administrador_restablece_la_password_sin_conocer_la_anterior()
    {
        var servicio = new UsuarioAdminService(new SecurityRepositoryFalso(_usuario));

        await servicio.RestablecerPasswordAsync(_usuario.Id, new RestablecerPasswordRequest { PasswordNueva = "Temporal99" });

        Assert.True(PasswordHasher.Verify("Temporal99", _usuario.PasswordHash));
    }

    [Fact]
    public void Solo_el_administrador_de_plataforma_elimina_grupos()
    {
        Assert.Contains(Permisos.PlataformaEliminarGrupos, Roles.PermisosDelAdministradorItinera);
        Assert.DoesNotContain(Permisos.PlataformaEliminarGrupos, Roles.PermisosDelAdministrador);
        Assert.DoesNotContain(Permisos.PlataformaEliminarGrupos, Roles.PermisosDelAgente);
    }

    [Fact]
    public void Solo_el_administrador_de_la_empresa_ve_el_rendimiento_del_equipo()
    {
        Assert.Contains(Permisos.RendimientoVer, Roles.PermisosDelAdministrador);
        Assert.DoesNotContain(Permisos.RendimientoVer, Roles.PermisosDelAgente);
        Assert.DoesNotContain(Permisos.RendimientoVer, Roles.PermisosDelAdministradorItinera);
    }

    [Fact]
    public void Solo_el_administrador_de_la_empresa_ve_la_auditoria()
    {
        Assert.Contains(Permisos.AuditoriaVer, Roles.PermisosDelAdministrador);
        Assert.DoesNotContain(Permisos.AuditoriaVer, Roles.PermisosDelAgente);
        Assert.DoesNotContain(Permisos.AuditoriaVer, Roles.PermisosDelAdministradorItinera);
    }

    private ClaimsPrincipal Logueado()
        => new(new ClaimsIdentity([new Claim(JwtRegisteredClaimNames.Sub, _usuario.Id.ToString())], "Bearer"));

    private sealed class SecurityRepositoryFalso(Usuario usuario) : ISecurityRepository
    {
        public Task<Usuario> GetByEmailAsync(string email)
            => Task.FromResult(usuario.Email == email ? usuario : null!);
        public Task<Usuario> GetByIdAsync(Guid id)
            => Task.FromResult(usuario.Id == id ? usuario : null!);
        public Task<List<Rol>> GetRolesDeUsuarioAsync(Guid usuarioId) => Task.FromResult(new List<Rol>());
        public Task<List<Permiso>> GetPermisosDeUsuarioAsync(Guid usuarioId) => Task.FromResult(new List<Permiso>());
        public Task<EmpresaDeUsuarioDto> GetEmpresaDeUsuarioAsync(Guid usuarioId)
            => Task.FromResult(new EmpresaDeUsuarioDto(1, "Viajes Sur", true, 1));
        public Task SaveAsync() => Task.CompletedTask;

        public Task<bool> ExisteRolAsync(string nombre) => throw new NotSupportedException();
        public Task<bool> ExisteGrupoAsync(string nombre, Guid? excluirId = null) => throw new NotSupportedException();
        public Task<GrupoUsuarios?> GetGrupoAsync(Guid id) => throw new NotSupportedException();
        public Task<List<Usuario>> BuscarUsuariosAsync(string texto) => throw new NotSupportedException();
        public Task<List<Rol>> GetRolesAsync() => throw new NotSupportedException();
        public Task<Rol> GetRolAsync(int id) => throw new NotSupportedException();
        public Task<List<Permiso>> GetPermisosAsync() => throw new NotSupportedException();
        public Task<Permiso> GetPermisoAsync(int id) => throw new NotSupportedException();
        public Task<List<GrupoUsuarios>> GetGruposAsync() => throw new NotSupportedException();
        public Task AddRolAsync(Rol rol) => throw new NotSupportedException();
        public Task AddGrupoAsync(GrupoUsuarios grupo) => throw new NotSupportedException();
        public Task AsignarRolAsync(Guid componenteId, int rolId) => throw new NotSupportedException();
        public Task QuitarRolAsync(Guid componenteId, int rolId) => throw new NotSupportedException();
        public Task AgregarMiembroAsync(Guid grupoId, Guid miembroId) => throw new NotSupportedException();
        public Task QuitarMiembroAsync(Guid grupoId, Guid miembroId) => throw new NotSupportedException();
        public Task EliminarGrupoAsync(Guid grupoId) => throw new NotSupportedException();
    }
}
