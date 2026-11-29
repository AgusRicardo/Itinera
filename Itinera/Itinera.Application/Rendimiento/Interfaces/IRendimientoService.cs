using Itinera.Application.Rendimiento.Dtos;

namespace Itinera.Application.Rendimiento.Interfaces;

public interface IRendimientoService
{
    Task<RendimientoEquipoResponse> ObtenerAsync(RendimientoEquipoRequest request);
}
