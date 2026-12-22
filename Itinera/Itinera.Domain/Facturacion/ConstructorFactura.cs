using Itinera.Domain.Propuestas;

namespace Itinera.Domain.Facturacion;

/// <summary>
/// Builder de <see cref="Factura"/>: arma la factura paso a paso y valida el resultado al construirla.
/// </summary>
public sealed class ConstructorFactura
{
    private readonly Factura _factura;
    private readonly Propuesta _propuesta;
    private readonly List<ConceptoFactura> _descuentos = [];

    private ConstructorFactura(Factura factura, Propuesta propuesta)
    {
        _factura = factura;
        _propuesta = propuesta;
    }

    public static ConstructorFactura Para(Propuesta propuesta, string numero, DateTime fechaVencimiento)
        => new(new Factura(numero, fechaVencimiento, propuesta), propuesta);

    /// <summary>La factura numerada por punto de venta y letra.</summary>
    public static ConstructorFactura Para(
        Propuesta propuesta,
        PuntoVenta puntoVenta,
        string letra,
        int numero,
        DatosFiscalesFactura datosFiscales,
        DateTime fechaVencimiento)
    {
        var constructor = Para(propuesta, Factura.FormatearNumero(letra, puntoVenta.Numero, numero), fechaVencimiento);
        constructor._factura.AsignarComprobante(puntoVenta, letra, numero, datosFiscales);
        return constructor;
    }

    /// <summary>Agrega una línea por actividad, agrupadas por destino.</summary>
    public ConstructorFactura ConCostoDelViaje()
    {
        if (_propuesta.CostoItinerarios <= 0)
            return this;

        foreach (var destino in _propuesta.Destinos.OrderBy(destino => destino.Orden))
        {
            var actividades = _propuesta.ObtenerItinerario(destino.DestinoId)?.Actividades ?? [];
            var nombre = $"{destino.Destino.Ciudad.Nombre} ({destino.FechaLlegada:dd/MM} al {destino.FechaPartida:dd/MM})";

            foreach (var actividad in actividades.OrderBy(actividad => actividad.FechaHoraInicio))
                _factura.AgregarDetalle(DetalleFactura.DeActividad(
                    nombre, actividad.Actividad.Nombre, _propuesta.CantidadViajeros, actividad.CostoFinal));
        }

        return this;
    }

    /// <summary>Opcional: sin cotización cargada, la factura se emite solo en dólares.</summary>
    public ConstructorFactura ConCotizacion(Cotizacion? cotizacion)
    {
        if (cotizacion is not null)
            _factura.InformarCotizacion(cotizacion);

        return this;
    }

    /// <summary>Los descuentos quedan pendientes: se calculan al construir, cuando ya se conoce el subtotal.</summary>
    public ConstructorFactura ConConcepto(ConceptoFactura concepto, decimal cantidad)
    {
        if (concepto.EsDescuento)
        {
            if (cantidad != 1 || _descuentos.Contains(concepto))
                throw new ArgumentException($"El descuento «{concepto.Descripcion}» se puede aplicar una sola vez.");

            _descuentos.Add(concepto);
            return this;
        }

        _factura.AgregarDetalle(concepto.Porcentaje is decimal porcentaje
            ? DetalleFactura.PorPorcentaje(concepto.Descripcion, porcentaje, _propuesta.CostoItinerarios)
            : new DetalleFactura(concepto.Descripcion, cantidad, concepto.Precio));

        return this;
    }

    public Factura Construir()
    {
        AplicarDescuentos();

        if (_factura.ImporteTotal <= 0)
            throw new ArgumentException("El importe total de la factura debe ser mayor a cero.");

        return _factura;
    }

    private void AplicarDescuentos()
    {
        var subtotal = _factura.ImporteTotal;

        foreach (var descuento in _descuentos)
            _factura.AgregarDetalle(DetalleFactura.DeDescuento(descuento, subtotal));

        _descuentos.Clear();
    }
}
