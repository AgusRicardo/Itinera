using Itinera.Application.Common.Interfaces;
using Itinera.Application.Common.Paginacion;

namespace Itinera.Application.Common.Services;

public abstract class PaginadoService<TEntidad, TResponse, TFiltro>(
    IPaginadoRepository<TEntidad, TFiltro> repositorio)
    : IPaginadoService<TResponse, TFiltro>, IExportableService<TResponse, TFiltro>
    where TFiltro : PaginacionRequest
{
    public async Task<Pagina<TResponse>> ObtenerPaginaAsync(TFiltro filtro)
    {
        var pagina = await repositorio.GetPaginaAsync(filtro);

        return pagina.Convertir(Convertir);
    }

    public const int MaximoExportacion = 5000;

    public async Task<List<TResponse>> ObtenerFiltradosAsync(TFiltro filtro)
        => Convertir(await repositorio.GetFiltradosAsync(filtro, MaximoExportacion));

    protected abstract List<TResponse> Convertir(IEnumerable<TEntidad> entidades);
}
