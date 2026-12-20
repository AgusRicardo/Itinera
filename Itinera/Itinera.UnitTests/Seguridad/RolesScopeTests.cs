using Itinera.Security.Application.Common;
using Xunit;

namespace Itinera.UnitTests.Seguridad;

public sealed class RolesScopeTests
{
    [Fact]
    public void AdministradorItinera_no_tiene_permisos_operativos()
    {
        Assert.DoesNotContain(
            Roles.PermisosDelAdministradorItinera,
            permiso => permiso.StartsWith("clientes.", StringComparison.Ordinal)
                || permiso.StartsWith("propuestas.", StringComparison.Ordinal)
                || permiso.StartsWith("itinerarios.", StringComparison.Ordinal)
                || permiso.StartsWith("facturacion.", StringComparison.Ordinal)
                || permiso.StartsWith("etiquetas.", StringComparison.Ordinal)
                || permiso.StartsWith("catalogos.operativos.", StringComparison.Ordinal));
    }

    [Fact]
    public void Administrador_del_tenant_no_administra_la_plataforma()
    {
        Assert.DoesNotContain(
            Roles.PermisosDelAdministrador,
            permiso => Roles.EsDePlataforma(permiso));
    }

    [Fact]
    public void Administrador_del_tenant_opera_como_agente_y_cambia_el_estado_de_clientes()
    {
        foreach (var permiso in Roles.PermisosDelAgente)
            Assert.Contains(permiso, Roles.PermisosDelAdministrador);

        Assert.Contains(Permisos.ClientesCambiarEstado, Roles.PermisosDelAdministrador);
        Assert.Contains(Permisos.PropuestasEliminar, Roles.PermisosDelAdministrador);
        Assert.Contains(Permisos.FacturacionAnular, Roles.PermisosDelAdministrador);
    }

    [Fact]
    public void Agente_no_elimina_propuestas_ni_anula_facturas()
    {
        Assert.DoesNotContain(Permisos.PropuestasEliminar, Roles.PermisosDelAgente);
        Assert.DoesNotContain(Permisos.FacturacionAnular, Roles.PermisosDelAgente);
    }

    [Fact]
    public void Agente_registra_clientes_pero_no_los_desactiva()
    {
        Assert.Contains(Permisos.ClientesCrear, Roles.PermisosDelAgente);
        Assert.Contains(Permisos.ClientesModificar, Roles.PermisosDelAgente);
        Assert.DoesNotContain(Permisos.ClientesCambiarEstado, Roles.PermisosDelAgente);
    }

    [Fact]
    public void Los_permisos_de_plataforma_se_identifican_por_prefijo()
    {
        Assert.True(Roles.EsDePlataforma(Permisos.PlataformaEmpresasVer));
        Assert.True(Roles.EsDePlataforma(Permisos.PlataformaUsuariosCrear));
        Assert.False(Roles.EsDePlataforma(Permisos.ClientesCrear));
    }

    [Fact]
    public void Agente_solo_lee_conceptos_y_el_administrador_los_modifica()
    {
        Assert.Contains(Permisos.ConceptosVer, Roles.PermisosDelAgente);
        Assert.DoesNotContain(Permisos.ConceptosModificar, Roles.PermisosDelAgente);
        Assert.Contains(Permisos.ConceptosModificar, Roles.PermisosDelAdministrador);
    }
}
