using Itinera.Application.Common.Interfaces;
using Itinera.Application.Common.Paginacion;
using Itinera.Domain.Facturacion;

namespace Itinera.Application.Cotizaciones.Interfaces;

public interface ICotizacionRepository : IPaginadoRepository<Cotizacion, ListadoRequest>
{
    /// <summary>La última cargada hasta esa fecha, inclusive.</summary>
    Task<Cotizacion?> GetVigenteAsync(DateOnly fecha);
    Task<Cotizacion?> GetByFechaAsync(DateOnly fecha);
    Task AddAsync(Cotizacion cotizacion);
    Task UpdateAsync(Cotizacion cotizacion);
}
