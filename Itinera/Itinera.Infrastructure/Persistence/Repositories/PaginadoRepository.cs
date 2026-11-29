using Itinera.Application.Common.Interfaces;
using Itinera.Application.Common.Paginacion;
using Microsoft.EntityFrameworkCore;

namespace Itinera.Infrastructure.Persistence.Repositories;

public abstract class PaginadoRepository<TEntidad, TFiltro> : IPaginadoRepository<TEntidad, TFiltro>
    where TFiltro : PaginacionRequest
{
    public Task<Pagina<TEntidad>> GetPaginaAsync(TFiltro filtro)
        => Ordenar(Filtrar(filtro), filtro).PaginarAsync(filtro);

    public Task<List<TEntidad>> GetFiltradosAsync(TFiltro filtro, int maximo)
        => Ordenar(Filtrar(filtro), filtro).Take(maximo).ToListAsync();

    protected abstract IQueryable<TEntidad> Filtrar(TFiltro filtro);

    /// <summary>El orden no puede tener empates: tiene que terminar en el identificador.</summary>
    protected abstract IOrderedQueryable<TEntidad> Ordenar(IQueryable<TEntidad> consulta, TFiltro filtro);
}
