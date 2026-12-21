using Itinera.Application.MediosPago.Dtos;
using Itinera.Application.MediosPago.Interfaces;
using Itinera.Application.MediosPago.Mappers;

namespace Itinera.Application.MediosPago.Services;

public sealed class MedioPagoService(IMedioPagoRepository medioPagoRepository) : IMedioPagoService
{
    public async Task<List<MedioPagoResponse>> ObtenerTodosAsync()
        => MedioPagoMapper.ToResponse(await medioPagoRepository.GetAllAsync());
}
