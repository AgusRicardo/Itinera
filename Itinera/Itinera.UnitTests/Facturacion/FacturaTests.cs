using Itinera.Api.Services.Facturacion;
using Itinera.Domain.Common;
using Itinera.Domain.Empresa;
using Itinera.Domain.Facturacion;
using Itinera.Domain.Propuestas;
using Itinera.Domain.Usuarios;
using Xunit;
using EmpresaEntidad = Itinera.Domain.Empresa.Empresa;

namespace Itinera.UnitTests.Facturacion;

public class FacturaTests
{
    [Fact]
    public void Registrar_pagos_debe_actualizar_saldo_y_estado()
    {
        var cliente = new Cliente("Ana", "Gomez", "ana@correo.com", "111");
        var empleado = new Empleado(
            "Juan",
            "Perez",
            "juan@correo.com",
            "222",
            new Cargo("Agente de viajes"),
            new EmpresaEntidad("Viajes SA", "30-12345678-9", "1122334455"));
        var propuesta = new Propuesta(cliente, empleado, 1000);
        AgregarActividadAlItinerario(propuesta);
        propuesta.Presentar();
        propuesta.Aceptar();

        var factura = new Factura("F-0001", DateTime.UtcNow.AddDays(30), propuesta);
        factura.AgregarDetalle(new DetalleFactura("Servicio de viaje", 1, 1000));

        factura.RegistrarPago(new Pago(400, DateTime.UtcNow, "Transferencia"));

        Assert.Equal(600, factura.SaldoPendiente);
        Assert.Equal(EstadoFactura.ParcialmentePagada, factura.Estado);

        factura.RegistrarPago(new Pago(600, DateTime.UtcNow, "Transferencia"));

        Assert.Equal(0, factura.SaldoPendiente);
        Assert.Equal(EstadoFactura.Pagada, factura.Estado);
    }

    [Fact]
    public void No_debe_aceptar_pagos_con_fecha_futura()
    {
        var factura = CrearFactura();

        Assert.Throws<ArgumentException>(() =>
            factura.RegistrarPago(new Pago(100, DateTime.UtcNow.AddDays(1), "Transferencia")));
    }

    [Fact]
    public void No_debe_anularse_una_factura_con_pagos()
    {
        var factura = CrearFactura();
        factura.RegistrarPago(new Pago(100, DateTime.UtcNow, "Transferencia"));

        Assert.Throws<InvalidOperationException>(() => factura.Anular());
    }

    [Fact]
    public void Una_factura_anulada_no_tiene_saldo_pendiente()
    {
        var factura = CrearFactura();

        factura.Anular();

        Assert.Equal((0m, 1000m), (factura.SaldoPendiente, factura.ImporteTotal));
    }

    [Fact]
    public void El_pdf_muestra_los_importes_en_dolares()
        => Assert.Equal("USD 1.234,50", GeneradorPdfFactura.Moneda(1234.5m));

    // Ruta básica de Factura.RegistrarPago: una prueba por cada camino independiente.
    [Fact]
    public void Ruta1_una_factura_anulada_no_admite_pagos()
    {
        var factura = CrearFactura();
        factura.Anular();

        Assert.Throws<InvalidOperationException>(() => factura.RegistrarPago(new Pago(100, DateTime.UtcNow, "Efectivo")));
    }

    [Fact]
    public void Ruta2_una_factura_pagada_no_admite_pagos()
    {
        var factura = CrearFactura();
        factura.RegistrarPago(new Pago(1000, DateTime.UtcNow, "Efectivo"));

        Assert.Throws<InvalidOperationException>(() => factura.RegistrarPago(new Pago(1, DateTime.UtcNow, "Efectivo")));
    }

    [Fact]
    public void Ruta3_el_importe_no_puede_superar_el_saldo()
    {
        var factura = CrearFactura();

        Assert.Throws<InvalidOperationException>(() => factura.RegistrarPago(new Pago(1500, DateTime.UtcNow, "Efectivo")));
        Assert.Equal(1000, factura.SaldoPendiente);
    }

    [Fact]
    public void Ruta4_un_pago_parcial_deja_la_factura_parcialmente_pagada()
    {
        var factura = CrearFactura();
        factura.RegistrarPago(new Pago(400, DateTime.UtcNow, "Efectivo"));

        Assert.Equal((600m, EstadoFactura.ParcialmentePagada), (factura.SaldoPendiente, factura.Estado));
    }

    [Fact]
    public void Ruta5_un_pago_por_el_total_deja_la_factura_pagada()
    {
        var factura = CrearFactura();
        factura.RegistrarPago(new Pago(1000, DateTime.UtcNow, "Efectivo"));

        Assert.Equal((0m, EstadoFactura.Pagada), (factura.SaldoPendiente, factura.Estado));
    }

    // Valores límite del importe del pago sobre una factura con saldo de 1000.
    [Theory]
    [InlineData("0", false)]
    [InlineData("0.01", true)]
    [InlineData("999.99", true)]
    [InlineData("1000", true)]
    [InlineData("1000.01", false)]
    public void Valores_limite_del_importe_del_pago(string importe, bool esValido)
    {
        var factura = CrearFactura();
        var registrar = () => factura.RegistrarPago(
            new Pago(decimal.Parse(importe, System.Globalization.CultureInfo.InvariantCulture), DateTime.UtcNow, "Efectivo"));

        if (esValido)
            registrar();
        else
            Assert.ThrowsAny<Exception>(registrar);
    }

    [Fact]
    public void El_constructor_arma_la_factura_con_el_viaje_y_los_conceptos()
    {
        var propuesta = CrearPropuestaAceptada();

        var factura = ConstructorFactura
            .Para(propuesta, "FAC-000001", DateTime.UtcNow.AddDays(30))
            .ConCostoDelViaje()
            .ConConcepto(new ConceptoFactura("Seguro", 100, 1), 2)
            .Construir();

        Assert.Equal((1, 200m), (factura.Detalles.Count, factura.ImporteTotal));
    }

    [Fact]
    public void No_debe_crearse_con_vencimiento_anterior_a_hoy()
    {
        var propuesta = CrearPropuestaAceptada();

        Assert.Throws<ArgumentException>(() =>
            new Factura("FAC-000001", FechaComercial.Hoy().AddDays(-1), propuesta));
    }

    [Fact]
    public void Un_detalle_porcentual_se_calcula_sobre_el_costo_del_viaje()
    {
        var detalle = DetalleFactura.PorPorcentaje("Comisión", 12.5m, 5000.1m);

        Assert.Equal((625.01m, 12.5m), (detalle.SubTotal, detalle.Porcentaje));
        Assert.Throws<InvalidOperationException>(() => DetalleFactura.PorPorcentaje("Comisión", 10, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => DetalleFactura.PorPorcentaje("Comisión", 101, 5000));
    }

    private static Factura CrearFactura()
    {
        var factura = new Factura(
            "FAC-000001",
            DateTime.UtcNow.AddDays(30),
            CrearPropuestaAceptada());
        factura.AgregarDetalle(new DetalleFactura("Servicio de viaje", 1, 1000));
        return factura;
    }

    private static Propuesta CrearPropuestaAceptada()
    {
        var cliente = new Cliente("Ana", "Gomez", "ana@correo.com", "111");
        var empleado = new Empleado(
            "Juan",
            "Perez",
            "juan@correo.com",
            "222",
            new Cargo("Agente de viajes"),
            new EmpresaEntidad("Viajes SA", "30-12345678-9", "1122334455"));
        var propuesta = new Propuesta(cliente, empleado, 1000);
        AgregarActividadAlItinerario(propuesta);
        propuesta.Presentar();
        propuesta.Aceptar();
        return propuesta;
    }

    private static void AgregarActividadAlItinerario(Propuesta propuesta)
    {
        var pais = new Pais("Italia");
        var ciudad = new Ciudad("Roma", pais);
        var destino = new Destino(ciudad);
        var actividad = new Actividad("Visita", "Visita", 0, 60, destino);

        propuesta.DefinirDestinos([new Estadia(destino, propuesta.FechaInicio, propuesta.FechaFin)]);
        propuesta.GuardarItinerario(
            destino.Id,
            string.Empty,
            [new ActividadItinerario(
                actividad,
                propuesta.FechaInicio.ToDateTime(new TimeOnly(9, 0), DateTimeKind.Utc),
                1,
                string.Empty,
                1)]);
    }
}
