using Itinera.Application.Common.Paginacion;

namespace Itinera.Application.Common.Interfaces;

public interface IPaginadoRepository<TEntidad, in TFiltro>
    where TFiltro : PaginacionRequest
{
    Task<Pagina<TEntidad>> GetPaginaAsync(TFiltro filtro);
    Task<List<TEntidad>> GetFiltradosAsync(TFiltro filtro, int maximo);
}
