using Itinera.Application.CategoriasIva.Dtos;
using Itinera.Application.Common.Interfaces;
using Itinera.Application.Common.Paginacion;

namespace Itinera.Application.CategoriasIva.Interfaces;

public interface ICategoriaIvaService : IPaginadoService<CategoriaIvaResponse, ListadoRequest>
{
    Task<List<CategoriaIvaResponse>> ObtenerTodasAsync();
    Task<CategoriaIvaResponse> ObtenerPorIdAsync(int id);
    Task<CategoriaIvaResponse> CrearAsync(CategoriaIvaRequest request);
    Task<CategoriaIvaResponse> ActualizarAsync(int id, CategoriaIvaRequest request);
    Task EliminarAsync(int id);
}
