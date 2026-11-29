using Itinera.Application.Common.Interfaces;
using Itinera.Application.Common.Textos;
using Itinera.Security.Application.Common;
using Itinera.Security.Application.Dtos;
using Itinera.Security.Application.Interfaces;
using Itinera.Security.Domain;
using Microsoft.EntityFrameworkCore;

namespace Itinera.Infrastructure.Persistence.Repositories.Seguridad;

public class SecurityRepository(AppDbContext context, ITenantContext tenantContext) : ISecurityRepository
{
    private readonly AppDbContext _context = context;
    private bool EsAdministradorPlataforma => tenantContext.EsAdministradorPlataforma;

    public Task<Usuario?> GetByEmailAsync(string email)
        => _context.Usuarios.FirstOrDefaultAsync(u => u.Email == email);

    public Task<Usuario?> GetByIdAsync(Guid id)
        => _context.Usuarios.FirstOrDefaultAsync(u => u.Id == id);

    public async Task<List<Rol>> GetRolesDeUsuarioAsync(Guid usuarioId)
    {
        var componentes = await ObtenerComponentesDeRolAsync(usuarioId);

        var rolesIds = await _context.UsuarioComponentRoles
            .Where(ucr => componentes.Contains(ucr.UsuarioComponentId))
            .Select(ucr => ucr.RolId)
            .Distinct()
            .ToListAsync();

        return await RolesConPermisos()
            .Where(r => rolesIds.Contains(r.Id))
            .ToListAsync();
    }

    public async Task<List<Permiso>> GetPermisosDeUsuarioAsync(Guid usuarioId)
    {
        var roles = await GetRolesDeUsuarioAsync(usuarioId);
        return roles.SelectMany(r => r.Permisos).Distinct().ToList();
    }

    public Task<EmpresaDeUsuarioDto?> GetEmpresaDeUsuarioAsync(Guid usuarioId)
        => _context.UsuariosEmpleados
            .IgnoreQueryFilters([AppDbContext.FiltroEmpresaActiva])
            .Where(vinculo => vinculo.UsuarioId == usuarioId && vinculo.Activo)
            .Select(vinculo => new EmpresaDeUsuarioDto(
                vinculo.Empleado.EmpresaId,
                vinculo.Empleado.Empresa.RazonSocial,
                vinculo.Empleado.Empresa.Activo,
                vinculo.Empleado.CargoId))
            .FirstOrDefaultAsync();

    public Task<bool> ExisteGrupoAsync(string nombre, Guid? excluirId = null)
        => _context.GruposUsuarios.AnyAsync(grupo => grupo.Nombre.ToLower() == nombre.ToLower() && grupo.Id != excluirId);

    public Task<bool> ExisteRolAsync(string nombre)
        => _context.Roles.AnyAsync(rol => rol.Nombre.ToLower() == nombre.ToLower());

    public Task<List<Usuario>> BuscarUsuariosAsync(string texto)
    {
        var busqueda = TextoBusqueda.Normalizar(texto);

        return _context.UsuariosVisiblesPara(tenantContext)
            .Where(u => AppDbContext.SinTildes(u.Nombre).Contains(busqueda)
                || AppDbContext.SinTildes(u.Email).Contains(busqueda))
            .OrderBy(u => u.Nombre)
            .Take(8)
            .ToListAsync();
    }

    public Task<List<Rol>> GetRolesAsync()
        => RolesConPermisos()
            .Where(rol => EsAdministradorPlataforma
                || !rol.Permisos.Any(permiso => Roles.EsDePlataforma(permiso.Codigo)))
            .OrderBy(r => r.Nombre)
            .ToListAsync();

    public Task<Rol?> GetRolAsync(int id)
        => RolesConPermisos()
            .Where(rol => EsAdministradorPlataforma
                || !rol.Permisos.Any(permiso => Roles.EsDePlataforma(permiso.Codigo)))
            .FirstOrDefaultAsync(r => r.Id == id);

    public Task<List<Permiso>> GetPermisosAsync()
        => _context.Permisos.OrderBy(p => p.Codigo).ToListAsync();

    public Task<Permiso?> GetPermisoAsync(int id)
        => _context.Permisos.FirstOrDefaultAsync(p => p.Id == id);

    public Task<List<GrupoUsuarios>> GetGruposAsync()
        => GruposConMiembros()
            .OrderBy(g => g.Nombre)
            .ToListAsync();

    public async Task AddRolAsync(Rol rol)
    {
        _context.Roles.Add(rol);
        await _context.SaveChangesAsync();
    }

    public Task<GrupoUsuarios?> GetGrupoAsync(Guid id)
        => GruposConMiembros().FirstOrDefaultAsync(grupo => grupo.Id == id);

    public async Task AddGrupoAsync(GrupoUsuarios grupo)
    {
        _context.GruposUsuarios.Add(grupo);
        await _context.SaveChangesAsync();
    }

    public async Task AsignarRolAsync(Guid componenteId, int rolId)
    {
        var existe = await _context.UsuarioComponentRoles
            .AnyAsync(ucr => ucr.UsuarioComponentId == componenteId && ucr.RolId == rolId);
        if (existe)
            return;

        var componente = await _context.UsuariosSeguridad
            .FirstOrDefaultAsync(c => c.Id == componenteId)
            ?? throw new KeyNotFoundException("Componente de seguridad no encontrado.");
        var rol = await _context.Roles.FirstOrDefaultAsync(r => r.Id == rolId)
            ?? throw new KeyNotFoundException("Rol no encontrado.");

        if (!EsAdministradorPlataforma
            && rol.Permisos.Any(permiso => Roles.EsDePlataforma(permiso.Codigo)))
        {
            throw new UnauthorizedAccessException(
                "Solo el administrador de plataforma puede asignar roles de plataforma.");
        }

        _context.UsuarioComponentRoles.Add(new UsuarioComponentRol(componente, rol));
        await _context.SaveChangesAsync();
    }

    public async Task QuitarRolAsync(Guid componenteId, int rolId)
    {
        var asignacion = await _context.UsuarioComponentRoles
            .FirstOrDefaultAsync(ucr => ucr.UsuarioComponentId == componenteId && ucr.RolId == rolId);
        if (asignacion is null)
            return;

        _context.UsuarioComponentRoles.Remove(asignacion);
        await _context.SaveChangesAsync();
    }

    public async Task AgregarMiembroAsync(Guid grupoId, Guid miembroId)
    {
        if (grupoId == miembroId)
            throw new InvalidOperationException("Un grupo no puede contenerse a sí mismo.");

        if (await AlcanzaDescendienteAsync(miembroId, grupoId))
            throw new InvalidOperationException("La operación produciría un ciclo de grupos.");

        var grupo = await GruposConMiembros()
            .FirstOrDefaultAsync(g => g.Id == grupoId)
            ?? throw new KeyNotFoundException("Grupo no encontrado.");
        var miembro = await _context.UsuariosSeguridad
            .FirstOrDefaultAsync(c => c.Id == miembroId)
            ?? throw new KeyNotFoundException("Miembro no encontrado.");

        grupo.Agregar(miembro);
        await _context.SaveChangesAsync();
    }

    public async Task QuitarMiembroAsync(Guid grupoId, Guid miembroId)
    {
        var miembro = await _context.GrupoMiembros
            .FirstOrDefaultAsync(gm => gm.GrupoId == grupoId && gm.MiembroId == miembroId);
        if (miembro is null)
            return;

        _context.GrupoMiembros.Remove(miembro);
        await _context.SaveChangesAsync();
    }

    // Las relaciones se quitan una por una para que la auditoría registre cada baja.
    public async Task EliminarGrupoAsync(Guid grupoId)
    {
        var grupo = await _context.GruposUsuarios
            .FirstOrDefaultAsync(g => g.Id == grupoId)
            ?? throw new KeyNotFoundException("Grupo no encontrado.");

        _context.GrupoMiembros.RemoveRange(await _context.GrupoMiembros
            .Where(gm => gm.GrupoId == grupoId || gm.MiembroId == grupoId)
            .ToListAsync());
        _context.UsuarioComponentRoles.RemoveRange(await _context.UsuarioComponentRoles
            .Where(ucr => ucr.UsuarioComponentId == grupoId)
            .ToListAsync());
        _context.GruposUsuarios.Remove(grupo);

        await _context.SaveChangesAsync();
    }

    public Task SaveAsync() => _context.SaveChangesAsync();

    private IQueryable<Rol> RolesConPermisos()
        => _context.Roles.Include(rol => rol.Permisos);

    private IQueryable<GrupoUsuarios> GruposConMiembros()
        => _context.GruposUsuarios
            .Include(grupo => grupo.GrupoMiembros)
            .ThenInclude(miembro => miembro.Miembro);

    private async Task<List<Guid>> ObtenerComponentesDeRolAsync(Guid usuarioId)
    {
        var aristas = await ObtenerAristasAsync();
        var componentes = new HashSet<Guid> { usuarioId };
        var cola = new Queue<Guid>();
        cola.Enqueue(usuarioId);

        while (cola.Count > 0)
        {
            var actual = cola.Dequeue();

            foreach (var arista in aristas.Where(a => a.MiembroId == actual))
            {
                if (componentes.Add(arista.GrupoId))
                    cola.Enqueue(arista.GrupoId);
            }
        }

        return componentes.ToList();
    }

    private async Task<bool> AlcanzaDescendienteAsync(Guid origenId, Guid buscadoId)
    {
        var aristas = await ObtenerAristasAsync();
        var visitados = new HashSet<Guid>();
        var pila = new Stack<Guid>();
        pila.Push(origenId);

        while (pila.Count > 0)
        {
            var actual = pila.Pop();
            if (actual == buscadoId)
                return true;
            if (!visitados.Add(actual))
                continue;

            foreach (var arista in aristas.Where(a => a.GrupoId == actual))
                pila.Push(arista.MiembroId);
        }

        return false;
    }

    private async Task<List<(Guid GrupoId, Guid MiembroId)>> ObtenerAristasAsync()
    {
        var aristas = await _context.GrupoMiembros
            .Select(gm => new { gm.GrupoId, gm.MiembroId })
            .ToListAsync();

        return aristas.Select(a => (a.GrupoId, a.MiembroId)).ToList();
    }
}
