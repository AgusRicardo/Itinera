using Itinera.Application.Common.Interfaces;

namespace Itinera.UnitTests.Common;

public sealed class UnidadDeTrabajoFake : IUnidadDeTrabajo
{
    public Task<T> EjecutarAsync<T>(Func<Task<T>> operacion) => operacion();
}
