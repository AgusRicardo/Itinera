using Itinera.Domain.Common;

namespace Itinera.Application.Rendimiento.Dtos;

public sealed record PropuestaRendimientoDto(int Id, int EmpleadoId, DateTime FechaCreacion, EstadoPropuesta Estado);

public sealed record FacturaRendimientoDto(
    int PropuestaId,
    int EmpleadoId,
    DateTime FechaEmision,
    DateTime FechaVencimiento,
    decimal ImporteTotal,
    decimal SaldoPendiente,
    bool Anulada);

public sealed record PresentacionRendimientoDto(int PropuestaId, DateTime Fecha);

public sealed record AgenteRendimientoDto(int Id, string Nombre, bool Activo);
