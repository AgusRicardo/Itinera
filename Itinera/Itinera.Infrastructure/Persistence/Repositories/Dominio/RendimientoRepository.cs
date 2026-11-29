using Itinera.Application.Common.Interfaces;
using Itinera.Application.Rendimiento.Dtos;
using Itinera.Application.Rendimiento.Interfaces;
using Itinera.Domain.Common;
using Itinera.Domain.Propuestas;
using Microsoft.EntityFrameworkCore;

namespace Itinera.Infrastructure.Persistence.Repositories.Dominio;

public sealed class RendimientoRepository(AppDbContext context, ITenantContext tenantContext) : IRendimientoRepository
{
    private static readonly string AccionPresentar = AccionAuditoria.PresentarPropuesta.ToString();

    public Task<List<AgenteRendimientoDto>> GetAgentesAsync()
        => context.Empleados
            .IgnoreQueryFilters([AppDbContext.FiltroPersonaActiva])
            .Where(empleado => empleado.EmpresaId == tenantContext.EmpresaId)
            .Select(empleado => new AgenteRendimientoDto(
                empleado.Id, empleado.Nombre + " " + empleado.Apellido, empleado.Activo))
            .ToListAsync();

    public Task<List<PropuestaRendimientoDto>> GetPropuestasAsync(DateTime desde, DateTime hasta, int? empleadoId)
        => context.Propuestas
            .IgnoreQueryFilters([AppDbContext.FiltroNoEliminada])
            .Where(propuesta => propuesta.FechaCreacion >= desde && propuesta.FechaCreacion < hasta)
            .Where(propuesta => empleadoId == null || propuesta.EmpleadoId == empleadoId)
            .Select(propuesta => new PropuestaRendimientoDto(
                propuesta.Id, propuesta.EmpleadoId, propuesta.FechaCreacion, (EstadoPropuesta)propuesta.EstadoPropuestaId))
            .ToListAsync();

    public Task<List<FacturaRendimientoDto>> GetFacturasAsync(int? empleadoId)
        => context.Facturas
            .Where(factura => empleadoId == null || factura.Propuesta.EmpleadoId == empleadoId)
            .Select(factura => new FacturaRendimientoDto(
                factura.PropuestaId,
                factura.Propuesta.EmpleadoId,
                factura.FechaEmision,
                factura.FechaVencimiento,
                factura.ImporteTotal,
                factura.SaldoPendiente,
                factura.EstadoFacturaId == (int)EstadoFactura.Anulada))
            .ToListAsync();

    public async Task<List<PresentacionRendimientoDto>> GetPresentacionesAsync(IReadOnlyCollection<int> propuestaIds)
    {
        if (propuestaIds.Count == 0)
            return [];

        var ids = propuestaIds.Select(id => id.ToString()).ToList();
        var primeras = await context.RegistrosAuditoria
            .Where(registro => registro.EmpresaId == tenantContext.EmpresaId
                && registro.Entidad == nameof(Propuesta)
                && registro.Accion == AccionPresentar
                && ids.Contains(registro.EntidadId))
            .GroupBy(registro => registro.EntidadId)
            .Select(grupo => new { grupo.Key, Fecha = grupo.Min(registro => registro.Fecha) })
            .ToListAsync();

        return primeras
            .Select(primera => new PresentacionRendimientoDto(int.Parse(primera.Key), primera.Fecha))
            .ToList();
    }
}
