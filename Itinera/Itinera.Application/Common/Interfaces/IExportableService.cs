using Itinera.Application.Common.Paginacion;

namespace Itinera.Application.Common.Interfaces;

/// <summary>Devuelve todo lo que coincide con el filtro de la grilla, para exportarlo.</summary>
public interface IExportableService<TResponse, in TFiltro>
    where TFiltro : PaginacionRequest
{
    Task<List<TResponse>> ObtenerFiltradosAsync(TFiltro filtro);
}
