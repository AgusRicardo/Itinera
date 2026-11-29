using Itinera.Domain.Propuestas;

namespace Itinera.Domain.Facturacion;

/// <summary>
/// Builder de <see cref="Factura"/>: arma la factura paso a paso y valida el resultado al construirla.
/// </summary>
public sealed class ConstructorFactura
{
    private readonly Factura _factura;
    private readonly Propuesta _propuesta;

    private ConstructorFactura(Factura factura, Propuesta propuesta)
    {
        _factura = factura;
        _propuesta = propuesta;
    }

    public static ConstructorFactura Para(Propuesta propuesta, string numero, DateTime fechaVencimiento)
        => new(new Factura(numero, fechaVencimiento, propuesta), propuesta);

    public ConstructorFactura ConCostoDelViaje()
    {
        if (_propuesta.CostoItinerarios > 0)
            _factura.AgregarDetalle(new DetalleFactura("Costo del viaje", 1, _propuesta.CostoItinerarios));

        return this;
    }

    public ConstructorFactura ConConcepto(ConceptoFactura concepto, decimal cantidad)
    {
        _factura.AgregarDetalle(concepto.Porcentaje is decimal porcentaje
            ? DetalleFactura.PorPorcentaje(concepto.Descripcion, porcentaje, _propuesta.CostoItinerarios)
            : new DetalleFactura(concepto.Descripcion, cantidad, concepto.Precio));

        return this;
    }

    public Factura Construir()
    {
        if (_factura.ImporteTotal <= 0)
            throw new ArgumentException("El importe total de la factura debe ser mayor a cero.");

        return _factura;
    }
}
