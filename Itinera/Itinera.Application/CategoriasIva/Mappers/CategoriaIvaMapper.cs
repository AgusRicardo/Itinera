using Itinera.Application.CategoriasIva.Dtos;
using Itinera.Domain.Facturacion;

namespace Itinera.Application.CategoriasIva.Mappers;

public static class CategoriaIvaMapper
{
    public static CategoriaIvaResponse ToResponse(CategoriaIva categoria) => new()
    {
        Id = categoria.Id,
        CodigoArca = categoria.CodigoArca,
        Nombre = categoria.Nombre,
        Abreviatura = categoria.Abreviatura,
        LetraComprobante = categoria.LetraComprobante,
        TipoDocumento = categoria.TipoDocumento
    };

    public static List<CategoriaIvaResponse> ToResponse(IEnumerable<CategoriaIva> categorias)
        => categorias.Select(ToResponse).ToList();
}
