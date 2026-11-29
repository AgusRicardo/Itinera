using Itinera.Infrastructure.Persistence;
using Xunit;

namespace Itinera.UnitTests.Common;

public sealed class DetalleAuditoriaTests
{
    [Fact]
    public void Describe_el_valor_anterior_y_el_nuevo_de_cada_campo()
    {
        var detalle = DetalleAuditoria.DescribirCambios(
        [
            ("RazonSocial", "Viajes Sur", "Viajes del Sur"),
            ("Telefono", "11 4555-0000", "11 4555-1234")
        ]);

        Assert.Equal("RazonSocial: Viajes Sur → Viajes del Sur; Telefono: 11 4555-0000 → 11 4555-1234", detalle);
    }

    [Fact]
    public void Nunca_guarda_la_contrasena()
    {
        var detalle = DetalleAuditoria.DescribirCambios([("PasswordHash", "hash-viejo", "hash-nuevo")]);

        Assert.Equal("PasswordHash: (oculto) → (oculto)", detalle);
        Assert.DoesNotContain("hash", detalle);
    }

    [Fact]
    public void Muestra_vacios_logicos_numeros_y_fechas_de_forma_legible()
    {
        var detalle = DetalleAuditoria.DescribirCambios(
        [
            ("Telefono", null, ""),
            ("Activo", true, false),
            ("Precio", 1234.5m, 99m),
            ("Fecha", new DateTime(2026, 11, 3, 14, 5, 0), new DateOnly(2026, 11, 4))
        ]);

        Assert.Equal(
            "Telefono: (vacío) → (vacío); Activo: Sí → No; Precio: 1234.5 → 99; Fecha: 03/11/2026 14:05 → 04/11/2026",
            detalle);
    }

    [Fact]
    public void Describe_los_valores_de_un_registro_eliminado()
    {
        var detalle = DetalleAuditoria.DescribirValores([("Id", 7), ("Nombre", "Playa")]);

        Assert.Equal("Id: 7; Nombre: Playa", detalle);
    }

    [Fact]
    public void Recorta_el_detalle_al_largo_de_la_columna()
    {
        var detalle = DetalleAuditoria.DescribirCambios([("Descripcion", "", new string('a', 3000))]);

        Assert.Equal(DetalleAuditoria.LargoMaximo, detalle.Length);
        Assert.EndsWith("…", detalle);
    }
}
