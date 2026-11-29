using Itinera.Security.Application.Dtos;
using Itinera.Security.Application.Interfaces;
using Itinera.Security.Domain;

namespace Itinera.Security.Application.Services;

public class GrupoAdminService(ISecurityRepository repository) : IGrupoAdminService
{
    public async Task<List<GrupoAdminResponse>> ObtenerTodosAsync()
    {
        var grupos = await repository.GetGruposAsync();
        var resultado = new List<GrupoAdminResponse>(grupos.Count);

        foreach (var grupo in grupos)
        {
            var roles = await repository.GetRolesDeUsuarioAsync(grupo.Id);
            resultado.Add(new GrupoAdminResponse(
                grupo.Id,
                grupo.Nombre,
                grupo.GrupoMiembros
                    .Select(gm => new MiembroGrupoResponse(gm.MiembroId, gm.Miembro?.Nombre ?? string.Empty))
                    .ToList(),
                roles.Select(r => r.Nombre).ToList()));
        }

        return resultado;
    }

    public async Task<GrupoAdminResponse> CrearAsync(CrearGrupoRequest request)
    {
        var nombre = request.Nombre.Trim();
        if (await repository.ExisteGrupoAsync(nombre))
            throw new InvalidOperationException("Ya existe un grupo con ese nombre.");

        var grupo = new GrupoUsuarios(nombre);
        await repository.AddGrupoAsync(grupo);

        return new GrupoAdminResponse(
            grupo.Id,
            grupo.Nombre,
            Array.Empty<MiembroGrupoResponse>(),
            Array.Empty<string>());
    }

    public async Task RenombrarAsync(Guid grupoId, RenombrarGrupoRequest request)
    {
        var grupo = await repository.GetGrupoAsync(grupoId)
            ?? throw new KeyNotFoundException("Grupo no encontrado.");
        var nombre = request.Nombre.Trim();

        if (await repository.ExisteGrupoAsync(nombre, grupoId))
            throw new InvalidOperationException("Ya existe un grupo con ese nombre.");

        grupo.Renombrar(nombre);
        await repository.SaveAsync();
    }

    public Task AgregarMiembroAsync(Guid grupoId, Guid miembroId)
        => repository.AgregarMiembroAsync(grupoId, miembroId);

    public Task QuitarMiembroAsync(Guid grupoId, Guid miembroId)
        => repository.QuitarMiembroAsync(grupoId, miembroId);

    public Task AsignarRolAsync(Guid grupoId, int rolId)
        => repository.AsignarRolAsync(grupoId, rolId);

    public Task QuitarRolAsync(Guid grupoId, int rolId)
        => repository.QuitarRolAsync(grupoId, rolId);

    public Task EliminarAsync(Guid grupoId)
        => repository.EliminarGrupoAsync(grupoId);
}
