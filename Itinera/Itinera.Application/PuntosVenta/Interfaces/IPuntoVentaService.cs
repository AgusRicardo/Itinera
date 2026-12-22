using Itinera.Application.Common.Interfaces;
using Itinera.Application.Common.Paginacion;
using Itinera.Application.PuntosVenta.Dtos;

namespace Itinera.Application.PuntosVenta.Interfaces;

public interface IPuntoVentaService : IPaginadoService<PuntoVentaResponse, ListadoRequest>
{
    Task<List<PuntoVentaResponse>> ObtenerTodosAsync();
    Task<PuntoVentaResponse> ObtenerPorIdAsync(int id);
    Task<PuntoVentaResponse> CrearAsync(PuntoVentaRequest request);
    Task<PuntoVentaResponse> ActualizarAsync(int id, PuntoVentaRequest request);
    Task EliminarAsync(int id);
}
