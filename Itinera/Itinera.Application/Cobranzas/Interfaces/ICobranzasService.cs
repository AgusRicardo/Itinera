using Itinera.Application.Cobranzas.Dtos;

namespace Itinera.Application.Cobranzas.Interfaces;

public interface ICobranzasService
{
    Task<CobranzasResponse> ObtenerAsync(int? empleadoId);
}
