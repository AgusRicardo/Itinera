using Itinera.Domain.Facturacion;

namespace Itinera.Application.MediosPago.Interfaces;

public interface IMedioPagoRepository
{
    Task<List<MedioPago>> GetAllAsync();
    Task<MedioPago?> GetByIdAsync(int id);
}
