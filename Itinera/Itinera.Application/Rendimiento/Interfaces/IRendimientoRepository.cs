using Itinera.Application.Rendimiento.Dtos;

namespace Itinera.Application.Rendimiento.Interfaces;

public interface IRendimientoRepository
{
    Task<List<AgenteRendimientoDto>> GetAgentesAsync();

    /// <summary>Propuestas creadas en el rango, incluidas las eliminadas.</summary>
    Task<List<PropuestaRendimientoDto>> GetPropuestasAsync(DateTime desde, DateTime hasta, int? empleadoId);

    Task<List<FacturaRendimientoDto>> GetFacturasAsync(int? empleadoId);

    /// <summary>La primera vez que se presentó cada propuesta, según la auditoría.</summary>
    Task<List<PresentacionRendimientoDto>> GetPresentacionesAsync(IReadOnlyCollection<int> propuestaIds);
}
