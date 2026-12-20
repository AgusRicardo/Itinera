namespace Itinera.Application.Common.Interfaces;

/// <summary>
/// Ejecuta una operación en una sola transacción: el cambio y su registro de auditoría
/// se guardan juntos, o no se guarda ninguno.
/// </summary>
public interface IUnidadDeTrabajo
{
    Task<T> EjecutarAsync<T>(Func<Task<T>> operacion);
}
