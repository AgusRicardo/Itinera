using Itinera.Application.PuntosVenta.Dtos;
using Itinera.Domain.Facturacion;

namespace Itinera.Application.PuntosVenta.Mappers;

public static class PuntoVentaMapper
{
    public static PuntoVentaResponse ToResponse(PuntoVenta puntoVenta) => new()
    {
        Id = puntoVenta.Id,
        Numero = puntoVenta.Numero,
        Sistema = puntoVenta.Sistema,
        Domicilio = puntoVenta.Domicilio,
        NombreFantasia = puntoVenta.NombreFantasia,
        Actividad = puntoVenta.Actividad
    };

    public static List<PuntoVentaResponse> ToResponse(IEnumerable<PuntoVenta> puntosVenta)
        => puntosVenta.Select(ToResponse).ToList();
}
