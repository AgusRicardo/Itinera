using Itinera.Application.Auditoria;
using Itinera.Domain.Common;
using Xunit;

namespace Itinera.UnitTests.Auditoria;

public sealed class CatalogoAuditoriaTests
{
    [Fact]
    public void Todas_las_acciones_tienen_tipo_y_nombre_legible()
    {
        var conTipo = CatalogoAuditoria.AccionesDe(Enum.GetValues<TipoAuditoria>());

        Assert.Equal(Enum.GetNames<AccionAuditoria>().Order(), conTipo.Order());
        Assert.All(conTipo, accion => Assert.NotEqual(accion, CatalogoAuditoria.DescribirAccion(accion)));
    }

    [Fact]
    public void El_filtro_de_sesiones_incluye_ingresos_fallidos_y_cierres()
        => Assert.Equal(
            ["CerrarSesion", "IniciarSesion", "InicioSesionFallido"],
            CatalogoAuditoria.AccionesDe([TipoAuditoria.Sesiones]).Order(StringComparer.Ordinal));
}
