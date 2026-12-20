using Itinera.Application.Common.Interfaces;
using Itinera.Application.Common.Paginacion;
using Itinera.Application.Cotizaciones.Dtos;

namespace Itinera.Application.Cotizaciones.Interfaces;

public interface ICotizacionService : IPaginadoService<CotizacionResponse, ListadoRequest>
{
    Task<CotizacionResponse?> ObtenerVigenteAsync(DateOnly? fecha);

    /// <summary>Carga la cotización de un día, o la corrige si ya estaba cargada.</summary>
    Task<CotizacionResponse> RegistrarAsync(RegistrarCotizacionRequest request);
}
