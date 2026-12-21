using Itinera.Application.MediosPago.Dtos;

namespace Itinera.Application.MediosPago.Interfaces;

public interface IMedioPagoService
{
    Task<List<MedioPagoResponse>> ObtenerTodosAsync();
}
