namespace Itinera.Security.Application.Common;

public sealed record PermisoDefinicion(string Codigo, string Descripcion);

/// <summary>Cada permiso habilita una sola acción sobre un solo recurso.</summary>
public static class Permisos
{
    public const string CatalogosVer = "catalogos.ver";
    public const string CargosCrear = "cargos.crear";
    public const string CargosModificar = "cargos.modificar";
    public const string CargosEliminar = "cargos.eliminar";

    public const string CatalogosOperativosVer = "catalogos.operativos.ver";
    public const string PaisesCrear = "paises.crear";
    public const string PaisesModificar = "paises.modificar";
    public const string PaisesEliminar = "paises.eliminar";
    public const string CiudadesCrear = "ciudades.crear";
    public const string CiudadesModificar = "ciudades.modificar";
    public const string CiudadesEliminar = "ciudades.eliminar";
    public const string DestinosCrear = "destinos.crear";
    public const string DestinosModificar = "destinos.modificar";
    public const string DestinosEliminar = "destinos.eliminar";
    public const string ActividadesCrear = "actividades.crear";
    public const string ActividadesModificar = "actividades.modificar";
    public const string ActividadesEliminar = "actividades.eliminar";

    public const string EtiquetasVer = "etiquetas.ver";
    public const string EtiquetasCrear = "etiquetas.crear";
    public const string EtiquetasModificar = "etiquetas.modificar";
    public const string EtiquetasEliminar = "etiquetas.eliminar";

    public const string ClientesVer = "clientes.ver";
    public const string ClientesCrear = "clientes.crear";
    public const string ClientesModificar = "clientes.modificar";
    public const string ClientesCambiarEstado = "clientes.cambiar-estado";

    public const string EmpleadosVer = "empleados.ver";
    public const string EmpleadosCrear = "empleados.crear";
    public const string EmpleadosModificar = "empleados.modificar";
    public const string EmpleadosDesactivar = "empleados.desactivar";

    public const string PropuestasVer = "propuestas.ver";
    public const string PropuestasCrear = "propuestas.crear";
    public const string PropuestasEditar = "propuestas.editar";
    public const string PropuestasPresentar = "propuestas.presentar";
    public const string PropuestasRegistrarRespuesta = "propuestas.registrar-respuesta";
    public const string PropuestasEliminar = "propuestas.eliminar";
    public const string PropuestasAsignarEmpleado = "propuestas.asignar-empleado";

    public const string ItinerariosEditar = "itinerarios.editar";
    public const string ItinerariosGenerarIa = "itinerarios.generar-ia";

    public const string FacturacionVer = "facturacion.ver";
    public const string FacturacionCrear = "facturacion.crear";
    public const string FacturacionRegistrarPago = "facturacion.registrar-pago";
    public const string FacturacionAnular = "facturacion.anular";
    public const string FacturacionModificarPago = "facturacion.modificar-pago";

    public const string ConceptosVer = "conceptos.ver";
    public const string ConceptosCrear = "conceptos.crear";
    public const string ConceptosModificar = "conceptos.modificar";
    public const string ConceptosEliminar = "conceptos.eliminar";
    public const string PuntosVentaVer = "puntos-venta.ver";
    public const string PuntosVentaCrear = "puntos-venta.crear";
    public const string PuntosVentaModificar = "puntos-venta.modificar";
    public const string PuntosVentaEliminar = "puntos-venta.eliminar";
    public const string CategoriasIvaVer = "categorias-iva.ver";
    public const string CategoriasIvaCrear = "categorias-iva.crear";
    public const string CategoriasIvaModificar = "categorias-iva.modificar";
    public const string CategoriasIvaEliminar = "categorias-iva.eliminar";
    public const string LetrasComprobanteVer = "letras-comprobante.ver";
    public const string LetrasComprobanteCrear = "letras-comprobante.crear";
    public const string LetrasComprobanteModificar = "letras-comprobante.modificar";
    public const string LetrasComprobanteEliminar = "letras-comprobante.eliminar";

    public const string CotizacionesVer = "cotizaciones.ver";
    public const string CotizacionesRegistrar = "cotizaciones.registrar";

    public const string CobranzasVer = "cobranzas.ver";

    public const string RendimientoVer = "rendimiento.ver";

    public const string AuditoriaVer = "auditoria.ver";

    public const string PlataformaEmpresasVer = "plataforma.empresas.ver";
    public const string PlataformaEmpresasCrear = "plataforma.empresas.crear";
    public const string PlataformaEmpresasModificar = "plataforma.empresas.modificar";
    public const string PlataformaEmpresasDesactivar = "plataforma.empresas.desactivar";

    public const string PlataformaUsuariosVer = "plataforma.usuarios.ver";
    public const string PlataformaUsuariosCrear = "plataforma.usuarios.crear";
    public const string PlataformaUsuariosAsignarEmpresa = "plataforma.usuarios.asignar-empresa";
    public const string PlataformaUsuariosAsignarRol = "plataforma.usuarios.asignar-rol";
    public const string PlataformaUsuariosQuitarRol = "plataforma.usuarios.quitar-rol";
    public const string PlataformaUsuariosRestablecerClave = "plataforma.usuarios.restablecer-clave";
    public const string PlataformaUsuariosActivar = "plataforma.usuarios.activar";
    public const string PlataformaUsuariosDesactivar = "plataforma.usuarios.desactivar";

    public const string PlataformaRolesVer = "plataforma.roles.ver";
    public const string PlataformaRolesCrear = "plataforma.roles.crear";
    public const string PlataformaRolesAsignarPermiso = "plataforma.roles.asignar-permiso";
    public const string PlataformaRolesQuitarPermiso = "plataforma.roles.quitar-permiso";

    public const string PlataformaGruposVer = "plataforma.grupos.ver";
    public const string PlataformaGruposCrear = "plataforma.grupos.crear";
    public const string PlataformaGruposModificar = "plataforma.grupos.modificar";
    public const string PlataformaGruposAgregarMiembro = "plataforma.grupos.agregar-miembro";
    public const string PlataformaGruposQuitarMiembro = "plataforma.grupos.quitar-miembro";
    public const string PlataformaGruposAsignarRol = "plataforma.grupos.asignar-rol";
    public const string PlataformaGruposQuitarRol = "plataforma.grupos.quitar-rol";
    public const string PlataformaEliminarGrupos = "plataforma.grupos.eliminar";

    public const string ClaimType = "permiso";

    public static readonly IReadOnlyList<PermisoDefinicion> Catalogo = new List<PermisoDefinicion>
    {
        new(CatalogosVer, "Ver catálogos base (cargos y estados)"),
        new(CargosCrear, "Crear cargos"),
        new(CargosModificar, "Modificar cargos"),
        new(CargosEliminar, "Eliminar cargos"),
        new(CatalogosOperativosVer, "Ver países, ciudades, destinos y actividades"),
        new(PaisesCrear, "Crear países"),
        new(PaisesModificar, "Modificar países"),
        new(PaisesEliminar, "Eliminar países"),
        new(CiudadesCrear, "Crear ciudades"),
        new(CiudadesModificar, "Modificar ciudades"),
        new(CiudadesEliminar, "Eliminar ciudades"),
        new(DestinosCrear, "Crear destinos"),
        new(DestinosModificar, "Modificar destinos"),
        new(DestinosEliminar, "Eliminar destinos"),
        new(ActividadesCrear, "Crear actividades"),
        new(ActividadesModificar, "Modificar actividades"),
        new(ActividadesEliminar, "Eliminar actividades"),
        new(EtiquetasVer, "Ver etiquetas"),
        new(EtiquetasCrear, "Crear etiquetas"),
        new(EtiquetasModificar, "Modificar etiquetas"),
        new(EtiquetasEliminar, "Eliminar etiquetas"),
        new(ClientesVer, "Ver clientes"),
        new(ClientesCrear, "Crear clientes"),
        new(ClientesModificar, "Modificar clientes"),
        new(ClientesCambiarEstado, "Activar y desactivar clientes"),
        new(EmpleadosVer, "Ver empleados"),
        new(EmpleadosCrear, "Crear empleados"),
        new(EmpleadosModificar, "Modificar empleados"),
        new(EmpleadosDesactivar, "Desactivar empleados"),
        new(PropuestasVer, "Ver propuestas"),
        new(PropuestasCrear, "Crear propuestas"),
        new(PropuestasEditar, "Editar propuestas"),
        new(PropuestasPresentar, "Presentar propuestas"),
        new(PropuestasRegistrarRespuesta, "Registrar respuesta del cliente"),
        new(PropuestasEliminar, "Eliminar propuestas"),
        new(PropuestasAsignarEmpleado, "Asignar la propuesta a otro empleado"),
        new(ItinerariosEditar, "Editar itinerarios"),
        new(ItinerariosGenerarIa, "Generar itinerarios con IA"),
        new(FacturacionVer, "Ver facturación"),
        new(FacturacionCrear, "Generar facturas"),
        new(FacturacionRegistrarPago, "Registrar pagos"),
        new(FacturacionAnular, "Anular facturas"),
        new(FacturacionModificarPago, "Modificar pagos registrados"),
        new(ConceptosVer, "Ver conceptos de facturación"),
        new(ConceptosCrear, "Crear conceptos de facturación"),
        new(ConceptosModificar, "Modificar conceptos de facturación"),
        new(ConceptosEliminar, "Eliminar conceptos de facturación"),
        new(PuntosVentaVer, "Ver puntos de venta"),
        new(PuntosVentaCrear, "Crear puntos de venta"),
        new(PuntosVentaModificar, "Modificar puntos de venta"),
        new(PuntosVentaEliminar, "Eliminar puntos de venta"),
        new(CategoriasIvaVer, "Ver categorías de IVA"),
        new(CategoriasIvaCrear, "Crear categorías de IVA"),
        new(CategoriasIvaModificar, "Modificar categorías de IVA"),
        new(CategoriasIvaEliminar, "Eliminar categorías de IVA"),
        new(LetrasComprobanteVer, "Ver letras por emisor y receptor"),
        new(LetrasComprobanteCrear, "Crear letras por emisor y receptor"),
        new(LetrasComprobanteModificar, "Modificar letras por emisor y receptor"),
        new(LetrasComprobanteEliminar, "Eliminar letras por emisor y receptor"),
        new(CotizacionesVer, "Ver la cotización del dólar"),
        new(CotizacionesRegistrar, "Cargar la cotización del dólar"),
        new(CobranzasVer, "Ver el reporte de cobranzas"),
        new(RendimientoVer, "Ver el rendimiento del equipo"),
        new(AuditoriaVer, "Ver la auditoría de la agencia"),
        new(PlataformaEmpresasVer, "Ver empresas"),
        new(PlataformaEmpresasCrear, "Crear empresas"),
        new(PlataformaEmpresasModificar, "Modificar empresas"),
        new(PlataformaEmpresasDesactivar, "Desactivar empresas"),
        new(PlataformaUsuariosVer, "Ver usuarios"),
        new(PlataformaUsuariosCrear, "Crear usuarios"),
        new(PlataformaUsuariosAsignarEmpresa, "Asignar un usuario a una empresa"),
        new(PlataformaUsuariosAsignarRol, "Asignar roles a un usuario"),
        new(PlataformaUsuariosQuitarRol, "Quitar roles a un usuario"),
        new(PlataformaUsuariosRestablecerClave, "Restablecer la contraseña de un usuario"),
        new(PlataformaUsuariosActivar, "Activar usuarios"),
        new(PlataformaUsuariosDesactivar, "Desactivar usuarios"),
        new(PlataformaRolesVer, "Ver roles y permisos"),
        new(PlataformaRolesCrear, "Crear roles"),
        new(PlataformaRolesAsignarPermiso, "Asignar permisos a un rol"),
        new(PlataformaRolesQuitarPermiso, "Quitar permisos a un rol"),
        new(PlataformaGruposVer, "Ver grupos"),
        new(PlataformaGruposCrear, "Crear grupos"),
        new(PlataformaGruposModificar, "Renombrar grupos"),
        new(PlataformaGruposAgregarMiembro, "Agregar miembros a un grupo"),
        new(PlataformaGruposQuitarMiembro, "Quitar miembros de un grupo"),
        new(PlataformaGruposAsignarRol, "Asignar roles a un grupo"),
        new(PlataformaGruposQuitarRol, "Quitar roles a un grupo"),
        new(PlataformaEliminarGrupos, "Eliminar grupos")
    };
}
