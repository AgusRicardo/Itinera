using Itinera.Security.Application.Interfaces;

namespace Itinera.UnitTests.Seguridad;

public sealed class RegistroAccesosFalso : IRegistroAccesos
{
    public List<string> Registros { get; } = [];

    public Task RegistrarInicioAsync(Guid usuarioId, int? empresaId)
    {
        Registros.Add($"Inicio {usuarioId}");
        return Task.CompletedTask;
    }

    public Task RegistrarInicioFallidoAsync(string email, Guid? usuarioId, string motivo)
    {
        Registros.Add($"Fallido {email} {motivo}");
        return Task.CompletedTask;
    }

    public Task RegistrarCierreAsync(Guid usuarioId)
    {
        Registros.Add($"Cierre {usuarioId}");
        return Task.CompletedTask;
    }
}
