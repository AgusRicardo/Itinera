using Itinera.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Itinera.Infrastructure.Persistence;

public sealed class UnidadDeTrabajo(AppDbContext context) : IUnidadDeTrabajo
{
    public async Task<T> EjecutarAsync<T>(Func<Task<T>> operacion)
    {
        if (context.Database.CurrentTransaction is not null)
            return await operacion();

        await using var transaccion = await context.Database.BeginTransactionAsync();
        var resultado = await operacion();
        await transaccion.CommitAsync();

        return resultado;
    }
}
