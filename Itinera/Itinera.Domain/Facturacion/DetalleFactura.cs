namespace Itinera.Domain.Facturacion;

public class DetalleFactura
{
    public int Id { get; private set; }
    public string Descripcion { get; private set; }
    public decimal Cantidad { get; private set; }
    public decimal PrecioUnitario { get; private set; }
    public decimal? Porcentaje { get; private set; }
    public decimal SubTotal { get; private set; }
    public bool EsDescuento => SubTotal < 0;

    /// <summary>Destino al que pertenece la actividad. Vacío en los conceptos.</summary>
    public string? Grupo { get; private set; }
    public int Orden { get; private set; }
    public int FacturaId { get; private set; }
    public Factura Factura { get; private set; }

    private DetalleFactura()
    {
    }

    public DetalleFactura(string descripcion, decimal cantidad, decimal precioUnitario)
    {
        if (string.IsNullOrWhiteSpace(descripcion))
            throw new ArgumentException("La descripción es obligatoria.", nameof(descripcion));
        if (cantidad <= 0)
            throw new ArgumentOutOfRangeException(nameof(cantidad));
        if (precioUnitario < 0)
            throw new ArgumentOutOfRangeException(nameof(precioUnitario));

        Descripcion = descripcion;
        Cantidad = cantidad;
        PrecioUnitario = precioUnitario;
        CalcularSubtotal();
    }

    /// <summary>Una actividad del viaje: un precio por cada viajero.</summary>
    public static DetalleFactura DeActividad(string destino, string actividad, int viajeros, decimal costo)
    {
        var precio = Math.Round(costo / viajeros, 2, MidpointRounding.AwayFromZero);
        var esExacto = precio * viajeros == costo;

        return new DetalleFactura(actividad, esExacto ? viajeros : 1, esExacto ? precio : costo) { Grupo = destino };
    }

    public static DetalleFactura PorPorcentaje(string descripcion, decimal porcentaje, decimal costoDelViaje)
    {
        if (porcentaje is <= 0 or > 100)
            throw new ArgumentOutOfRangeException(
                nameof(porcentaje), "El porcentaje debe ser mayor a 0 y hasta 100.");
        if (costoDelViaje <= 0)
            throw new InvalidOperationException(
                "La propuesta no tiene costo de itinerarios para calcular el porcentaje.");

        var importe = Math.Round(costoDelViaje * porcentaje / 100, 2, MidpointRounding.AwayFromZero);

        return new DetalleFactura(descripcion, 1, importe) { Porcentaje = porcentaje };
    }

    /// <summary>Una línea que resta. El porcentaje se calcula sobre el subtotal de la factura.</summary>
    public static DetalleFactura DeDescuento(ConceptoFactura descuento, decimal subtotal)
    {
        if (!descuento.EsDescuento)
            throw new ArgumentException("El concepto no es un descuento.", nameof(descuento));

        var importe = descuento.Porcentaje is decimal porcentaje
            ? Math.Round(subtotal * porcentaje / 100, 2, MidpointRounding.AwayFromZero)
            : descuento.Precio;
        var detalle = new DetalleFactura(descuento.Descripcion, 1, importe) { Porcentaje = descuento.Porcentaje };
        detalle.PrecioUnitario = -importe;
        detalle.CalcularSubtotal();

        return detalle;
    }

    internal void Ubicar(int orden) => Orden = orden;

    public void CalcularSubtotal() => SubTotal = Cantidad * PrecioUnitario;
}
