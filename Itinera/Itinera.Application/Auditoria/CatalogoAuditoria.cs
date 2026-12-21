using Itinera.Domain.Common;

namespace Itinera.Application.Auditoria;

/// <summary>Nombres legibles de las acciones y los elementos que guarda la auditoría.</summary>
public static class CatalogoAuditoria
{
    private static readonly IReadOnlyDictionary<AccionAuditoria, (string Nombre, TipoAuditoria Tipo)> Acciones =
        new Dictionary<AccionAuditoria, (string, TipoAuditoria)>
        {
            [AccionAuditoria.Crear] = ("Alta", TipoAuditoria.Altas),
            [AccionAuditoria.Modificar] = ("Modificación", TipoAuditoria.Modificaciones),
            [AccionAuditoria.Activar] = ("Activación", TipoAuditoria.Modificaciones),
            [AccionAuditoria.Desactivar] = ("Desactivación", TipoAuditoria.Bajas),
            [AccionAuditoria.Eliminar] = ("Eliminación", TipoAuditoria.Bajas),
            [AccionAuditoria.CrearPropuesta] = ("Propuesta creada", TipoAuditoria.Propuestas),
            [AccionAuditoria.ModificarPropuesta] = ("Propuesta modificada", TipoAuditoria.Propuestas),
            [AccionAuditoria.CambiarDestinoPropuesta] = ("Destino cambiado", TipoAuditoria.Propuestas),
            [AccionAuditoria.AplicarItinerarioIA] = ("Itinerario de la IA aplicado", TipoAuditoria.Propuestas),
            [AccionAuditoria.ModificarItinerario] = ("Itinerario modificado", TipoAuditoria.Propuestas),
            [AccionAuditoria.PresentarPropuesta] = ("Propuesta presentada", TipoAuditoria.Propuestas),
            [AccionAuditoria.RegistrarRespuestaPropuesta] = ("Respuesta del cliente", TipoAuditoria.Propuestas),
            [AccionAuditoria.EliminarPropuesta] = ("Propuesta eliminada", TipoAuditoria.Propuestas),
            [AccionAuditoria.CrearFactura] = ("Factura generada", TipoAuditoria.Facturacion),
            [AccionAuditoria.RegistrarPagoFactura] = ("Pago registrado", TipoAuditoria.Facturacion),
            [AccionAuditoria.ModificarPagoFactura] = ("Pago modificado", TipoAuditoria.Facturacion),
            [AccionAuditoria.AnularFactura] = ("Factura anulada", TipoAuditoria.Facturacion),
            [AccionAuditoria.IniciarSesion] = ("Inicio de sesión", TipoAuditoria.Sesiones),
            [AccionAuditoria.InicioSesionFallido] = ("Inicio de sesión fallido", TipoAuditoria.Sesiones),
            [AccionAuditoria.CerrarSesion] = ("Cierre de sesión", TipoAuditoria.Sesiones)
        };

    private static readonly IReadOnlyDictionary<string, string> Entidades = new Dictionary<string, string>
    {
        ["Pais"] = "País",
        ["ConceptoFactura"] = "Concepto",
        ["Cotizacion"] = "Cotización",
        ["Sesion"] = "Sesión",
        ["GrupoUsuarios"] = "Grupo",
        ["GrupoMiembro"] = "Miembro de grupo",
        ["UsuarioComponentRol"] = "Rol asignado",
        ["UsuarioEmpleado"] = "Usuario de empleado",
        ["RolPermiso"] = "Permiso de rol"
    };

    public static IReadOnlyList<string> AccionesDe(IEnumerable<TipoAuditoria> tipos)
        => Acciones
            .Where(accion => tipos.Contains(accion.Value.Tipo))
            .Select(accion => accion.Key.ToString())
            .ToList();

    public static string DescribirAccion(string accion)
        => Enum.TryParse<AccionAuditoria>(accion, out var conocida) && Acciones.TryGetValue(conocida, out var datos)
            ? datos.Nombre
            : accion;

    public static string DescribirEntidad(string entidad)
        => Entidades.GetValueOrDefault(entidad, entidad);
}
