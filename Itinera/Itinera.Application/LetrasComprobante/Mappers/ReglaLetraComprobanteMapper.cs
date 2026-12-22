using Itinera.Application.LetrasComprobante.Dtos;
using Itinera.Domain.Facturacion;

namespace Itinera.Application.LetrasComprobante.Mappers;

public static class ReglaLetraComprobanteMapper
{
    public static ReglaLetraComprobanteResponse ToResponse(ReglaLetraComprobante regla) => new()
    {
        Id = regla.Id,
        Emisor = regla.Emisor,
        Receptor = regla.Receptor,
        Letra = regla.Letra
    };

    public static List<ReglaLetraComprobanteResponse> ToResponse(IEnumerable<ReglaLetraComprobante> reglas)
        => reglas.Select(ToResponse).ToList();
}
