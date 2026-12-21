using Itinera.Application.MediosPago.Interfaces;
using Itinera.Domain.Facturacion;
using Microsoft.EntityFrameworkCore;

namespace Itinera.Infrastructure.Persistence.Repositories.Dominio;

public class MedioPagoRepository(AppDbContext context) : IMedioPagoRepository
{
    private readonly AppDbContext _context = context;

    public Task<List<MedioPago>> GetAllAsync()
        => _context.MediosPago
            .AsNoTracking()
            .OrderBy(medioPago => medioPago.Id)
            .ToListAsync();

    /// <summary>Con seguimiento: se asigna a los pagos y no debe volver a insertarse.</summary>
    public Task<MedioPago?> GetByIdAsync(int id)
        => _context.MediosPago.FirstOrDefaultAsync(medioPago => medioPago.Id == id);
}
