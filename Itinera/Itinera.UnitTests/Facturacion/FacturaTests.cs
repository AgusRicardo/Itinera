using Itinera.Api.Services.Exportacion;
using Itinera.Application.Common.Auditoria;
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
    private static readonly MedioPago Transferencia = new("Transferencia");
    private static readonly MedioPago Efectivo = new("Efectivo");
    private static readonly DatosFiscalesFactura DatosFiscales =
        new("IVA EXENTO", "Consumidor Final", TipoDocumento.Dni, "30111222");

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

        factura.RegistrarPago(new Pago(400, DateTime.UtcNow, Transferencia));

        Assert.Equal(600, factura.SaldoPendiente);
        Assert.Equal(EstadoFactura.ParcialmentePagada, factura.Estado);

        factura.RegistrarPago(new Pago(600, DateTime.UtcNow, Transferencia));

        Assert.Equal(0, factura.SaldoPendiente);
        Assert.Equal(EstadoFactura.Pagada, factura.Estado);
    }

    [Fact]
    public void No_debe_aceptar_pagos_con_fecha_futura()
    {
        var factura = CrearFactura();

        Assert.Throws<ArgumentException>(() =>
            factura.RegistrarPago(new Pago(100, DateTime.UtcNow.AddDays(1), Transferencia)));
    }

    [Fact]
    public void No_debe_anularse_una_factura_con_pagos()
    {
        var factura = CrearFactura();
        factura.RegistrarPago(new Pago(100, DateTime.UtcNow, Transferencia));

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
        => Assert.Equal("USD 1.234,50", FormatoPdf.Moneda(1234.5m));

    // Ruta básica de Factura.RegistrarPago: una prueba por cada camino independiente.
    [Fact]
    public void Ruta1_una_factura_anulada_no_admite_pagos()
    {
        var factura = CrearFactura();
        factura.Anular();

        Assert.Throws<InvalidOperationException>(() => factura.RegistrarPago(new Pago(100, DateTime.UtcNow, Efectivo)));
    }

    [Fact]
    public void Ruta2_una_factura_pagada_no_admite_pagos()
    {
        var factura = CrearFactura();
        factura.RegistrarPago(new Pago(1000, DateTime.UtcNow, Efectivo));

        Assert.Throws<InvalidOperationException>(() => factura.RegistrarPago(new Pago(1, DateTime.UtcNow, Efectivo)));
    }

    [Fact]
    public void Ruta3_el_importe_no_puede_superar_el_saldo()
    {
        var factura = CrearFactura();

        Assert.Throws<InvalidOperationException>(() => factura.RegistrarPago(new Pago(1500, DateTime.UtcNow, Efectivo)));
        Assert.Equal(1000, factura.SaldoPendiente);
    }

    [Fact]
    public void Ruta4_un_pago_parcial_deja_la_factura_parcialmente_pagada()
    {
        var factura = CrearFactura();
        factura.RegistrarPago(new Pago(400, DateTime.UtcNow, Efectivo));

        Assert.Equal((600m, EstadoFactura.ParcialmentePagada), (factura.SaldoPendiente, factura.Estado));
    }

    [Fact]
    public void Ruta5_un_pago_por_el_total_deja_la_factura_pagada()
    {
        var factura = CrearFactura();
        factura.RegistrarPago(new Pago(1000, DateTime.UtcNow, Efectivo));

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
            new Pago(decimal.Parse(importe, System.Globalization.CultureInfo.InvariantCulture), DateTime.UtcNow, Efectivo));

        if (esValido)
            registrar();
        else
            Assert.ThrowsAny<Exception>(registrar);
    }

    [Fact]
    public void La_auditoria_de_un_pago_guarda_el_saldo_y_el_estado_anteriores()
    {
        var factura = FacturarSoloElViaje(CrearPropuestaAceptada(costoDelViaje: 1000));
        var antes = FotoAuditoria.De(factura);

        factura.RegistrarPago(new Pago(400, DateTime.UtcNow, Efectivo));

        Assert.Equal(
            "Estado: Pendiente → Parcialmente pagada; Saldo pendiente: 1000 → 600",
            antes.DescribirCambiosHasta(FotoAuditoria.De(factura)));
    }

    [Fact]
    public void El_viaje_se_factura_por_actividad_y_agrupado_por_destino()
    {
        var propuesta = CrearPropuestaAceptada(costoDelViaje: 250);
        var detalle = Assert.Single(FacturarSoloElViaje(propuesta).Detalles);

        Assert.Equal(("Visita", 1m, 250m, 250m), (detalle.Descripcion, detalle.Cantidad, detalle.PrecioUnitario, detalle.SubTotal));
        Assert.StartsWith("Roma (", detalle.Grupo);
    }

    [Theory]
    [InlineData(3, 135, 3, 45)]
    [InlineData(3, 100, 1, 100)]
    public void La_suma_de_una_actividad_siempre_coincide_con_su_costo(
        int viajeros, decimal costo, decimal cantidad, decimal precio)
    {
        var detalle = DetalleFactura.DeActividad("Roma", "Coliseo", viajeros, costo);

        Assert.Equal((cantidad, precio, costo), (detalle.Cantidad, detalle.PrecioUnitario, detalle.SubTotal));
    }

    [Fact]
    public void Un_pago_en_pesos_descuenta_su_equivalente_en_dolares()
    {
        var factura = CrearFactura();
        var cotizacion = CrearCotizacion(1450);

        factura.RegistrarPago(Pago.EnPesos(580_000, cotizacion, DateTime.UtcNow, Transferencia));

        var pago = Assert.Single(factura.Pagos);
        Assert.Equal((400m, 580_000m, 1450m, Moneda.ARS), (pago.Importe, pago.ImporteRecibido, pago.CotizacionAplicada, pago.Moneda));
        Assert.Equal(600, factura.SaldoPendiente);
    }

    [Theory]
    [InlineData("1000", "1450")]
    [InlineData("333.33", "1437.77")]
    [InlineData("0.01", "999.99")]
    public void Pagar_el_saldo_convertido_a_pesos_deja_la_factura_pagada(string saldo, string valor)
    {
        var dolares = decimal.Parse(saldo, System.Globalization.CultureInfo.InvariantCulture);
        var cotizacion = CrearCotizacion(decimal.Parse(valor, System.Globalization.CultureInfo.InvariantCulture));
        var factura = new Factura("FAC-000001", DateTime.UtcNow.AddDays(30), CrearPropuestaAceptada());
        factura.AgregarDetalle(new DetalleFactura("Viaje", 1, dolares));

        factura.RegistrarPago(Pago.EnPesos(
            Math.Round(dolares * cotizacion.Valor, 2), cotizacion, DateTime.UtcNow, Efectivo));

        Assert.Equal((0m, EstadoFactura.Pagada), (factura.SaldoPendiente, factura.Estado));
    }

    [Fact]
    public void No_se_aceptan_pesos_que_superen_el_saldo_ni_que_no_lleguen_a_un_centavo()
    {
        var factura = CrearFactura();
        var cotizacion = CrearCotizacion(1450);

        Assert.Throws<InvalidOperationException>(() =>
            factura.RegistrarPago(Pago.EnPesos(1_450_100, cotizacion, DateTime.UtcNow, Efectivo)));
        Assert.Throws<ArgumentException>(() => Pago.EnPesos(5, cotizacion, DateTime.UtcNow, Efectivo));
    }

    [Fact]
    public void La_cotizacion_no_puede_ser_futura_ni_cero()
    {
        var hoy = DateOnly.FromDateTime(FechaComercial.Hoy());

        Assert.Throws<ArgumentException>(() => new Cotizacion(1, hoy.AddDays(1), 1450));
        Assert.Throws<ArgumentException>(() => new Cotizacion(1, hoy, 0.001m));
    }

    private static Cotizacion CrearCotizacion(decimal valor)
        => new(1, DateOnly.FromDateTime(FechaComercial.Hoy()), valor);

    [Fact]
    public void Se_puede_facturar_solo_el_viaje()
    {
        var propuesta = CrearPropuestaAceptada(costoDelViaje: 250);

        Assert.Equal(250, FacturarSoloElViaje(propuesta).ImporteTotal);
    }

    [Fact]
    public void No_se_elimina_una_propuesta_con_una_factura_activa()
    {
        var propuesta = CrearPropuestaAceptada(costoDelViaje: 250);
        var factura = FacturarSoloElViaje(propuesta);
        propuesta.Facturas.Add(factura);

        Assert.Contains("FAC-000001", Assert.Throws<InvalidOperationException>(propuesta.Eliminar).Message);

        factura.Anular();
        propuesta.Eliminar();

        Assert.Equal(EstadoPropuesta.Eliminada, propuesta.Estado);
    }

    private static Factura FacturarSoloElViaje(Propuesta propuesta)
        => ConstructorFactura
            .Para(propuesta, "FAC-000001", DateTime.UtcNow.AddDays(30))
            .ConCostoDelViaje()
            .Construir();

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
    public void Los_descuentos_se_calculan_sobre_el_subtotal_sin_importar_el_orden()
    {
        var factura = CrearConstructor(costoDelViaje: 1000)
            .ConConcepto(new ConceptoFactura("Efectivo", 0, 1, 10, esDescuento: true), 1)
            .ConConcepto(new ConceptoFactura("Luna de miel", 50, 1, esDescuento: true), 1)
            .ConConcepto(new ConceptoFactura("Seguro", 100, 1), 2)
            .Construir();

        Assert.Equal([1000m, 200m, -120m, -50m], factura.Detalles.OrderBy(detalle => detalle.Orden).Select(detalle => detalle.SubTotal));
        Assert.Equal((1030m, 1030m), (factura.ImporteTotal, factura.SaldoPendiente));
        Assert.Contains("Descuentos: Efectivo (-120), Luna de miel (-50)", FotoAuditoria.De(factura).Describir());
    }

    [Theory]
    [InlineData(0, 100)]
    [InlineData(1000, null)]
    public void Un_descuento_no_puede_dejar_la_factura_en_cero(int importe, int? porcentaje)
    {
        var descuento = new ConceptoFactura("Promoción", importe, 1, porcentaje, esDescuento: true);

        Assert.Throws<ArgumentException>(() => CrearConstructor(1000).ConConcepto(descuento, 1).Construir());
    }

    [Fact]
    public void Un_descuento_se_aplica_una_sola_vez()
    {
        var descuento = new ConceptoFactura("Promoción", 100, 1, esDescuento: true);

        Assert.Throws<ArgumentException>(() => CrearConstructor(1000).ConConcepto(descuento, 2));
        Assert.Throws<ArgumentException>(() => CrearConstructor(1000).ConConcepto(descuento, 1).ConConcepto(descuento, 1));
    }

    [Fact]
    public void Un_descuento_fijo_debe_tener_importe()
        => Assert.Throws<ArgumentException>(() => new ConceptoFactura("Promoción", 0, 1, esDescuento: true));

    private static ConstructorFactura CrearConstructor(decimal costoDelViaje)
        => ConstructorFactura
            .Para(CrearPropuestaAceptada(costoDelViaje), "FAC-000001", DateTime.UtcNow.AddDays(30))
            .ConCostoDelViaje();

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

    [Fact]
    public void Modificar_un_pago_recalcula_el_saldo_y_el_estado()
    {
        var factura = CrearFactura();
        var pago = new Pago(400, DateTime.UtcNow, Efectivo, registradoPor: " Laura Gómez ");
        factura.RegistrarPago(pago);

        factura.ModificarPago(pago, 1000, DateTime.UtcNow.AddDays(-1), Transferencia, " Santander nro 123 ");

        Assert.Equal((0m, EstadoFactura.Pagada), (factura.SaldoPendiente, factura.Estado));
        Assert.Equal((1000m, "Transferencia", "Santander nro 123", "Laura Gómez"),
            (pago.Importe, pago.MedioPago.Descripcion, pago.Referencia, pago.RegistradoPor));

        factura.ModificarPago(pago, 250, DateTime.UtcNow, Efectivo, null);

        Assert.Equal((750m, EstadoFactura.ParcialmentePagada), (factura.SaldoPendiente, factura.Estado));
        Assert.Null(pago.Referencia);
    }

    [Fact]
    public void Modificar_un_pago_no_puede_superar_el_saldo_y_lo_deja_como_estaba()
    {
        var factura = CrearFactura();
        var primero = new Pago(600, DateTime.UtcNow, Efectivo);
        var segundo = new Pago(300, DateTime.UtcNow, Efectivo);
        factura.RegistrarPago(primero);
        factura.RegistrarPago(segundo);

        Assert.Throws<InvalidOperationException>(() =>
            factura.ModificarPago(segundo, 401, DateTime.UtcNow, Efectivo, null));
        Assert.Throws<ArgumentException>(() =>
            factura.ModificarPago(segundo, 100, DateTime.UtcNow.AddDays(1), Efectivo, null));
        Assert.Throws<ArgumentException>(() =>
            factura.ModificarPago(new Pago(1, DateTime.UtcNow, Efectivo), 1, DateTime.UtcNow, Efectivo, null));

        Assert.Equal((100m, 300m), (factura.SaldoPendiente, segundo.Importe));
    }

    [Fact]
    public void Modificar_un_pago_en_pesos_usa_la_cotizacion_con_la_que_se_registro()
    {
        var factura = CrearFactura();
        var pago = Pago.EnPesos(290_000, CrearCotizacion(1450), DateTime.UtcNow, Transferencia);
        factura.RegistrarPago(pago);

        factura.ModificarPago(pago, 725_000, DateTime.UtcNow, Transferencia, null);

        Assert.Equal((500m, 725_000m, 1450m, Moneda.ARS), (pago.Importe, pago.ImporteRecibido, pago.CotizacionAplicada, pago.Moneda));
        Assert.Equal(500m, factura.SaldoPendiente);
    }

    [Fact]
    public void La_factura_se_numera_por_letra_y_punto_de_venta()
    {
        var propuesta = CrearPropuestaAceptada(500);
        typeof(Propuesta).GetProperty(nameof(Propuesta.EmpresaId))!.SetValue(propuesta, 3);
        var puntoVenta = new PuntoVenta(4, "Web Service", "Sarmiento 900", null, "Agencia de viajes", propuesta.EmpresaId);

        var factura = ConstructorFactura.Para(propuesta, puntoVenta, "C", 28, DatosFiscales, DateTime.UtcNow.AddDays(10))
            .ConCostoDelViaje()
            .Construir();

        Assert.Equal(("FACT C 00004-000028", "C", 28), (factura.Numero, factura.Letra, factura.NumeroComprobante));
        Assert.Same(puntoVenta, factura.PuntoVenta);
        Assert.Equal(("IVA EXENTO", "Consumidor Final", TipoDocumento.Dni, "30111222"),
            (factura.CondicionIvaEmisor, factura.CategoriaIvaReceptor, factura.TipoDocumentoReceptor, factura.DocumentoReceptor));
    }

    [Fact]
    public void El_comprobante_exige_una_letra_valida_y_un_punto_de_venta_de_la_agencia()
    {
        var factura = CrearFactura();
        typeof(Factura).GetProperty(nameof(Factura.EmpresaId))!.SetValue(factura, 3);
        var propio = new PuntoVenta(1, "x", "x", null, "x", factura.EmpresaId);
        var ajeno = new PuntoVenta(1, "x", "x", null, "x", factura.EmpresaId + 1);

        Assert.Throws<ArgumentException>(() => factura.AsignarComprobante(propio, "Z", 1, DatosFiscales));
        Assert.Throws<ArgumentException>(() => factura.AsignarComprobante(ajeno, "A", 1, DatosFiscales));
        Assert.Throws<ArgumentOutOfRangeException>(() => factura.AsignarComprobante(propio, "A", 0, DatosFiscales));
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

    private static Propuesta CrearPropuestaAceptada(decimal costoDelViaje = 0)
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
        AgregarActividadAlItinerario(propuesta, costoDelViaje);
        propuesta.Presentar();
        propuesta.Aceptar();
        return propuesta;
    }

    private static void AgregarActividadAlItinerario(Propuesta propuesta, decimal costo = 0)
    {
        var pais = new Pais("Italia");
        var ciudad = new Ciudad("Roma", pais);
        var destino = new Destino(ciudad);
        var actividad = new Actividad("Visita", "Visita", costo, 60, destino);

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
