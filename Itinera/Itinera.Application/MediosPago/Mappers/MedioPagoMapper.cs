using Itinera.Application.MediosPago.Dtos;
using Itinera.Domain.Facturacion;

namespace Itinera.Application.MediosPago.Mappers;

public static class MedioPagoMapper
{
    public static MedioPagoResponse ToResponse(MedioPago medioPago) => new()
    {
        Id = medioPago.Id,
        Descripcion = medioPago.Descripcion
    };

    public static List<MedioPagoResponse> ToResponse(IEnumerable<MedioPago> mediosPago)
        => mediosPago.Select(ToResponse).ToList();
}
