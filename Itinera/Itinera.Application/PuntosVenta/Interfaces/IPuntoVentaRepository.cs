using Itinera.Application.Common.Interfaces;
using Itinera.Application.Common.Paginacion;
using Itinera.Domain.Facturacion;

namespace Itinera.Application.PuntosVenta.Interfaces;

public interface IPuntoVentaRepository : IPaginadoRepository<PuntoVenta, ListadoRequest>
{
    Task AddAsync(PuntoVenta puntoVenta);
    Task<PuntoVenta?> GetByIdAsync(int id);
    Task<List<PuntoVenta>> GetAllAsync();
    Task<bool> ExisteNumeroAsync(int numero, int? idExcluido);
    Task UpdateAsync(PuntoVenta puntoVenta);
}
