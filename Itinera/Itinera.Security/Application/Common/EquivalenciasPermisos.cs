namespace Itinera.Security.Application.Common;

/// <summary>
/// Permisos generales «gestionar» que se dividieron en uno por acción. Permite que los roles
/// creados antes de la división conserven lo que podían hacer.
/// </summary>
public static class EquivalenciasPermisos
{
    /// <summary>Permiso nuevo y los permisos anteriores que, juntos, habilitaban esa acción.</summary>
    private static readonly IReadOnlyDictionary<string, string[]> Requeridos = new Dictionary<string, string[]>
    {
        [Permisos.CargosCrear] = ["catalogos.gestionar"],
        [Permisos.CargosModificar] = ["catalogos.gestionar"],
        [Permisos.CargosEliminar] = ["catalogos.gestionar"],
        [Permisos.PaisesCrear] = ["catalogos.operativos.gestionar"],
        [Permisos.PaisesModificar] = ["catalogos.operativos.gestionar"],
        [Permisos.PaisesEliminar] = ["catalogos.operativos.gestionar"],
        [Permisos.CiudadesCrear] = ["catalogos.operativos.gestionar"],
        [Permisos.CiudadesModificar] = ["catalogos.operativos.gestionar"],
        [Permisos.CiudadesEliminar] = ["catalogos.operativos.gestionar"],
        [Permisos.DestinosCrear] = ["catalogos.operativos.gestionar"],
        [Permisos.DestinosModificar] = ["catalogos.operativos.gestionar"],
        [Permisos.DestinosEliminar] = ["catalogos.operativos.gestionar"],
        [Permisos.ActividadesCrear] = ["catalogos.operativos.gestionar"],
        [Permisos.ActividadesModificar] = ["catalogos.operativos.gestionar"],
        [Permisos.ActividadesEliminar] = ["catalogos.operativos.gestionar"],
        [Permisos.EtiquetasCrear] = ["etiquetas.gestionar"],
        [Permisos.EtiquetasModificar] = ["etiquetas.gestionar"],
        [Permisos.EtiquetasEliminar] = ["etiquetas.gestionar"],
        [Permisos.ClientesCrear] = ["clientes.gestionar"],
        [Permisos.ClientesModificar] = ["clientes.gestionar"],
        [Permisos.ClientesCambiarEstado] = ["clientes.gestionar"],
        [Permisos.EmpleadosCrear] = ["empleados.gestionar"],
        [Permisos.EmpleadosModificar] = ["empleados.gestionar"],
        [Permisos.EmpleadosDesactivar] = ["empleados.gestionar"],
        [Permisos.ConceptosCrear] = ["conceptos.gestionar"],
        [Permisos.ConceptosModificar] = ["conceptos.gestionar"],
        [Permisos.ConceptosEliminar] = ["conceptos.gestionar"],
        [Permisos.PlataformaEmpresasVer] = ["plataforma.empresas.gestionar"],
        [Permisos.PlataformaEmpresasCrear] = ["plataforma.empresas.gestionar"],
        [Permisos.PlataformaEmpresasModificar] = ["plataforma.empresas.gestionar"],
        [Permisos.PlataformaEmpresasDesactivar] = ["plataforma.empresas.gestionar"],
        [Permisos.PlataformaUsuariosCrear] = ["plataforma.usuarios.gestionar"],
        [Permisos.PlataformaUsuariosAsignarEmpresa] = ["plataforma.usuarios.gestionar"],
        [Permisos.PlataformaUsuariosVer] = ["plataforma.usuarios.gestionar", "seguridad.gestionar"],
        [Permisos.PlataformaUsuariosAsignarRol] = ["plataforma.usuarios.gestionar", "seguridad.gestionar"],
        [Permisos.PlataformaUsuariosQuitarRol] = ["plataforma.usuarios.gestionar", "seguridad.gestionar"],
        [Permisos.PlataformaUsuariosRestablecerClave] = ["plataforma.usuarios.gestionar", "seguridad.gestionar"],
        [Permisos.PlataformaUsuariosActivar] = ["plataforma.usuarios.gestionar", "seguridad.gestionar"],
        [Permisos.PlataformaUsuariosDesactivar] = ["plataforma.usuarios.gestionar", "seguridad.gestionar"],
        [Permisos.PlataformaRolesVer] = ["plataforma.roles.gestionar", "seguridad.gestionar"],
        [Permisos.PlataformaRolesCrear] = ["plataforma.roles.gestionar", "seguridad.gestionar"],
        [Permisos.PlataformaRolesAsignarPermiso] = ["plataforma.roles.gestionar", "seguridad.gestionar"],
        [Permisos.PlataformaRolesQuitarPermiso] = ["plataforma.roles.gestionar", "seguridad.gestionar"],
        [Permisos.PlataformaGruposVer] = ["plataforma.grupos.gestionar", "seguridad.gestionar"],
        [Permisos.PlataformaGruposCrear] = ["plataforma.grupos.gestionar", "seguridad.gestionar"],
        [Permisos.PlataformaGruposModificar] = ["plataforma.grupos.gestionar", "seguridad.gestionar"],
        [Permisos.PlataformaGruposAgregarMiembro] = ["plataforma.grupos.gestionar", "seguridad.gestionar"],
        [Permisos.PlataformaGruposQuitarMiembro] = ["plataforma.grupos.gestionar", "seguridad.gestionar"],
        [Permisos.PlataformaGruposAsignarRol] = ["plataforma.grupos.gestionar", "seguridad.gestionar"],
        [Permisos.PlataformaGruposQuitarRol] = ["plataforma.grupos.gestionar", "seguridad.gestionar"]
    };

    public static IReadOnlyList<string> Convertir(IEnumerable<string> codigosAnteriores)
    {
        var anteriores = codigosAnteriores.ToHashSet();

        return Requeridos
            .Where(equivalencia => equivalencia.Value.All(anteriores.Contains))
            .Select(equivalencia => equivalencia.Key)
            .ToList();
    }
}
