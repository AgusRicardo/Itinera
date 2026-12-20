using Itinera.Domain.Common;
using Itinera.Domain.Facturacion;
using Itinera.Domain.Propuestas;

namespace Itinera.Application.Common.Auditoria;

/// <summary>
/// Valores de una propuesta o una factura en un momento dado. Comparando la foto de antes
/// con la de después se obtiene qué cambió, con el valor original de cada dato.
/// </summary>
public sealed class FotoAuditoria
{
    private readonly IReadOnlyList<(string Campo, object? Valor)> _valores;

    private FotoAuditoria(params (string Campo, object? Valor)[] valores) => _valores = valores;

    public static FotoAuditoria De(Propuesta propuesta)
        => new(
            ("Estado", propuesta.Estado),
            ("Presupuesto", propuesta.Presupuesto),
            ("Viajeros", propuesta.CantidadViajeros),
            ("Inicio", propuesta.FechaInicio),
            ("Fin", propuesta.FechaFin),
            ("Intensidad", propuesta.IntensidadViaje),
            ("Preferencias", propuesta.Preferencias),
            ("Destinos", string.Join(", ", propuesta.Destinos
                .OrderBy(item => item.Orden)
                .Select(item => $"{item.Destino?.Ciudad?.Nombre} ({item.FechaLlegada:dd/MM} al {item.FechaPartida:dd/MM})"))),
            ("Actividades del itinerario", string.Join(", ", propuesta.Itinerarios
                .SelectMany(itinerario => itinerario.Actividades)
                .OrderBy(item => item.FechaHoraInicio)
                .Select(item => item.Actividad?.Nombre))),
            ("Costo de los itinerarios", propuesta.CostoItinerarios));

    public static FotoAuditoria De(Factura factura)
        => new(
            ("Número", factura.Numero),
            ("Estado", factura.Estado == EstadoFactura.ParcialmentePagada ? "Parcialmente pagada" : factura.Estado.ToString()),
            ("Descuentos", string.Join(", ", factura.Detalles
                .Where(detalle => detalle.EsDescuento)
                .Select(detalle => $"{detalle.Descripcion} ({DetalleAuditoria.FormatearImporte(detalle.SubTotal)})"))),
            ("Total", factura.ImporteTotal),
            ("Saldo pendiente", factura.SaldoPendiente),
            ("Cotización", factura.CotizacionEmision),
            ("Vencimiento", DateOnly.FromDateTime(factura.FechaVencimiento)));

    public string Describir() => DetalleAuditoria.DescribirValores(_valores
        .Where(valor => valor.Valor is not null and not ""));

    public string DescribirCambiosHasta(FotoAuditoria despues)
        => DetalleAuditoria.DescribirCambios(_valores
            .Zip(despues._valores, (antes, ahora) => (antes.Campo, antes.Valor, ahora.Valor))
            .Where(cambio => !Equals(cambio.Item2, cambio.Item3)));
}
