using Itinera.Application.Propuestas.Services;
using Itinera.Security.Application.Common;
using Xunit;

namespace Itinera.UnitTests.Propuestas;

public sealed class EmpleadoResponsableTests
{
    [Fact]
    public void Quien_puede_asignar_elige_a_cualquier_empleado()
        => Assert.Equal(7, EmpleadoResponsable.Resolver(7, empleadoDeLaSesion: 3, puedeAsignarOtroEmpleado: true));

    [Fact]
    public void El_agente_puede_crear_la_propuesta_a_su_nombre()
        => Assert.Equal(3, EmpleadoResponsable.Resolver(3, empleadoDeLaSesion: 3, puedeAsignarOtroEmpleado: false));

    [Fact]
    public void El_agente_no_puede_asignarla_a_otro_empleado()
        => Assert.Throws<InvalidOperationException>(
            () => EmpleadoResponsable.Resolver(7, empleadoDeLaSesion: 3, puedeAsignarOtroEmpleado: false));

    [Fact]
    public void Sin_empleado_en_la_sesion_no_puede_crear_sin_el_permiso()
        => Assert.Throws<InvalidOperationException>(
            () => EmpleadoResponsable.Resolver(7, empleadoDeLaSesion: null, puedeAsignarOtroEmpleado: false));

    [Fact]
    public void Solo_el_administrador_de_la_agencia_asigna_propuestas_a_otro_empleado()
    {
        Assert.Contains(Permisos.PropuestasAsignarEmpleado, Roles.PermisosDelAdministrador);
        Assert.DoesNotContain(Permisos.PropuestasAsignarEmpleado, Roles.PermisosDelAgente);
        Assert.DoesNotContain(Permisos.PropuestasAsignarEmpleado, Roles.PermisosDelAdministradorItinera);
    }
}
