namespace Itinera.Security.Application.Common;

public static class Roles
{
    public const string Administrador = "Administrador";
    public const string AdministradorItinera = "AdministradorItinera";
    public const string Agente = "Agente";

    public static bool EsDePlataforma(string codigoPermiso)
        => codigoPermiso.StartsWith("plataforma.", StringComparison.Ordinal);

    /// <summary>
    /// Permisos del agente: opera clientes, propuestas, itinerarios, catálogos operativos y facturación.
    /// </summary>
    // TODO: los catálogos operativos (países, ciudades, destinos y actividades) son datos globales
    // sin EmpresaId, pero hoy el agente puede crearlos y editarlos.
    // Definir si la escritura queda solo para el administrador de la plataforma o se mantiene
    // en el agente y el administrador del tenant (hoy está en los dos).
    public static readonly IReadOnlyList<string> PermisosDelAgente = new List<string>
    {
        Permisos.CatalogosVer,
        Permisos.CatalogosOperativosVer,
        Permisos.PaisesCrear,
        Permisos.PaisesModificar,
        Permisos.PaisesEliminar,
        Permisos.CiudadesCrear,
        Permisos.CiudadesModificar,
        Permisos.CiudadesEliminar,
        Permisos.DestinosCrear,
        Permisos.DestinosModificar,
        Permisos.DestinosEliminar,
        Permisos.ActividadesCrear,
        Permisos.ActividadesModificar,
        Permisos.ActividadesEliminar,
        Permisos.EtiquetasVer,
        Permisos.EtiquetasCrear,
        Permisos.EtiquetasModificar,
        Permisos.EtiquetasEliminar,
        Permisos.ClientesVer,
        Permisos.ClientesCrear,
        Permisos.ClientesModificar,
        Permisos.EmpleadosVer,
        Permisos.PropuestasVer,
        Permisos.PropuestasCrear,
        Permisos.PropuestasEditar,
        Permisos.PropuestasPresentar,
        Permisos.PropuestasRegistrarRespuesta,
        Permisos.ItinerariosEditar,
        Permisos.ItinerariosGenerarIa,
        Permisos.FacturacionVer,
        Permisos.FacturacionCrear,
        Permisos.FacturacionRegistrarPago,
        Permisos.ConceptosVer,
        Permisos.CotizacionesVer,
        Permisos.PuntosVentaVer,
        Permisos.LetrasComprobanteVer,
        Permisos.CategoriasIvaVer
    };

    /// <summary>
    /// El administrador del tenant opera como agente y además activa y desactiva los clientes de su empresa,
    /// puede eliminar propuestas, asignarlas a otro empleado, anular facturas, administrar los conceptos de facturación
    /// ver el rendimiento de su equipo y la auditoría de la agencia.
    /// No administra usuarios, roles ni grupos: eso es exclusivo de la plataforma.
    /// </summary>
    public static readonly IReadOnlyList<string> PermisosDelAdministrador = PermisosDelAgente
        .Concat(new[]
        {
            Permisos.ClientesCambiarEstado,
            Permisos.PropuestasEliminar,
            Permisos.PropuestasAsignarEmpleado,
            Permisos.FacturacionAnular,
            Permisos.FacturacionModificarPago,
            Permisos.ConceptosCrear,
            Permisos.ConceptosModificar,
            Permisos.ConceptosEliminar,
            Permisos.PuntosVentaCrear,
            Permisos.PuntosVentaModificar,
            Permisos.PuntosVentaEliminar,
            Permisos.CategoriasIvaCrear,
            Permisos.CategoriasIvaModificar,
            Permisos.CategoriasIvaEliminar,
            Permisos.LetrasComprobanteCrear,
            Permisos.LetrasComprobanteModificar,
            Permisos.LetrasComprobanteEliminar,
            Permisos.CotizacionesRegistrar,
            Permisos.CobranzasVer,
            Permisos.RendimientoVer,
            Permisos.AuditoriaVer
        })
        .ToList();

    /// <summary>
    /// El administrador de la plataforma administra empresas, usuarios, roles y grupos.
    /// No opera nada propio de una empresa: ni clientes, ni propuestas, ni itinerarios, ni facturación.
    /// </summary>
    public static readonly IReadOnlyList<string> PermisosDelAdministradorItinera = new List<string>
    {
        Permisos.CatalogosVer,
        Permisos.CargosCrear,
        Permisos.CargosModificar,
        Permisos.CargosEliminar,
        Permisos.PlataformaEmpresasVer,
        Permisos.PlataformaEmpresasCrear,
        Permisos.PlataformaEmpresasModificar,
        Permisos.PlataformaEmpresasDesactivar,
        Permisos.PlataformaUsuariosVer,
        Permisos.PlataformaUsuariosCrear,
        Permisos.PlataformaUsuariosAsignarEmpresa,
        Permisos.PlataformaUsuariosAsignarRol,
        Permisos.PlataformaUsuariosQuitarRol,
        Permisos.PlataformaUsuariosRestablecerClave,
        Permisos.PlataformaUsuariosActivar,
        Permisos.PlataformaUsuariosDesactivar,
        Permisos.PlataformaRolesVer,
        Permisos.PlataformaRolesCrear,
        Permisos.PlataformaRolesAsignarPermiso,
        Permisos.PlataformaRolesQuitarPermiso,
        Permisos.PlataformaGruposVer,
        Permisos.PlataformaGruposCrear,
        Permisos.PlataformaGruposModificar,
        Permisos.PlataformaGruposAgregarMiembro,
        Permisos.PlataformaGruposQuitarMiembro,
        Permisos.PlataformaGruposAsignarRol,
        Permisos.PlataformaGruposQuitarRol,
        Permisos.PlataformaEliminarGrupos
    };
}
