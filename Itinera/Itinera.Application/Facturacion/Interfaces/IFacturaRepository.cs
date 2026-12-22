using Itinera.Application.Common.Interfaces;
using Itinera.Application.Common.Paginacion;
using Itinera.Domain.Facturacion;

namespace Itinera.Application.Facturacion.Interfaces;

public interface IFacturaRepository : IPaginadoRepository<Factura, ListadoComercialRequest>
{
    Task AddAsync(Factura factura);
    Task<Factura?> GetByIdAsync(int id);
    Task<List<Factura>> GetAllAsync();
    Task<bool> ExisteActivaPorPropuestaAsync(int propuestaId);
    Task<int> GetSiguienteNumeroComprobanteAsync(int empresaId, int puntoVentaId, string letra);
    Task UpdateAsync(Factura factura);
}
