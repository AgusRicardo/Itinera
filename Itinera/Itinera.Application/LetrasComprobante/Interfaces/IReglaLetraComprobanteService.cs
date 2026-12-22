using Itinera.Application.LetrasComprobante.Dtos;
using Itinera.Application.Common.Interfaces;
using Itinera.Application.Common.Paginacion;

namespace Itinera.Application.LetrasComprobante.Interfaces;

public interface IReglaLetraComprobanteService : IPaginadoService<ReglaLetraComprobanteResponse, ListadoRequest>
{
    Task<ReglaLetraComprobanteResponse> ObtenerPorIdAsync(int id);
    Task<ReglaLetraComprobanteResponse> CrearAsync(ReglaLetraComprobanteRequest request);
    Task<ReglaLetraComprobanteResponse> ActualizarAsync(int id, ReglaLetraComprobanteRequest request);
    Task EliminarAsync(int id);
}
