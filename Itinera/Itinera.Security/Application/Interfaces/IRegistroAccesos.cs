namespace Itinera.Security.Application.Interfaces;

/// <summary>
/// Registra en la auditoría los inicios y cierres de sesión.
/// </summary>
public interface IRegistroAccesos
{
    Task RegistrarInicioAsync(Guid usuarioId, int? empresaId);
    Task RegistrarInicioFallidoAsync(string email, Guid? usuarioId, string motivo);
    Task RegistrarCierreAsync(Guid usuarioId);
}
