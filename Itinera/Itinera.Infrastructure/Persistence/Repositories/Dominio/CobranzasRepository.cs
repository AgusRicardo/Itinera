using Itinera.Application.Cobranzas.Dtos;
using Itinera.Application.Cobranzas.Interfaces;
using Itinera.Domain.Common;
using Itinera.Domain.Facturacion;
using Microsoft.EntityFrameworkCore;

namespace Itinera.Infrastructure.Persistence.Repositories.Dominio;

public sealed class CobranzasRepository(AppDbContext context) : ICobranzasRepository
{
    public Task<List<FacturaPendienteDto>> GetPendientesAsync(int? empleadoId)
        => Facturas(empleadoId)
            .Where(factura => factura.SaldoPendiente > 0 && factura.EstadoFacturaId != (int)EstadoFactura.Anulada)
            .Select(factura => new FacturaPendienteDto(
                factura.Propuesta.ClienteId,
                factura.Propuesta.Cliente.Nombre + " " + factura.Propuesta.Cliente.Apellido,
                factura.Propuesta.Cliente.Email,
                factura.Propuesta.Cliente.Telefono,
                factura.FechaVencimiento,
                factura.SaldoPendiente))
            .ToListAsync();

    public Task<List<PagoCobradoDto>> GetPagosAsync(int? empleadoId)
        => Facturas(empleadoId)
            .SelectMany(factura => factura.Pagos, (factura, pago) => new PagoCobradoDto(
                factura.Propuesta.ClienteId,
                pago.Fecha,
                factura.FechaEmision,
                pago.Importe,
                pago.Moneda,
                pago.ImporteRecibido))
            .ToListAsync();

    public Task<List<AgenteCobranzaResponse>> GetAgentesAsync()
        => Facturas(null)
            .Select(factura => new
            {
                factura.Propuesta.EmpleadoId,
                Nombre = factura.Propuesta.Empleado.Nombre + " " + factura.Propuesta.Empleado.Apellido
            })
            .Distinct()
            .OrderBy(agente => agente.Nombre)
            .Select(agente => new AgenteCobranzaResponse(agente.EmpleadoId, agente.Nombre))
            .ToListAsync();

    /// <summary>La deuda sigue existiendo aunque el cliente esté inactivo. El filtro por empresa se mantiene.</summary>
    private IQueryable<Factura> Facturas(int? empleadoId)
        => context.Facturas
            .AsNoTracking()
            .IgnoreQueryFilters([
                AppDbContext.FiltroNoEliminada,
                AppDbContext.FiltroPersonaActiva,
                AppDbContext.FiltroEmpresaActiva
            ])
            .Where(factura => empleadoId == null || factura.Propuesta.EmpleadoId == empleadoId);
}
