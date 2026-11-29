using Itinera.Application.Common.Interfaces;
using Itinera.Domain.Common;
using Itinera.Infrastructure.Persistence;
using Itinera.Security.Application.Interfaces;

namespace Itinera.Infrastructure.Servicios;

public sealed class RegistroAccesos(AppDbContext context, ITenantContext tenantContext) : IRegistroAccesos
{
    private const string Entidad = "Sesion";

    public Task RegistrarInicioAsync(Guid usuarioId, int? empresaId)
        => GuardarAsync(new RegistroAuditoria(
            usuarioId, empresaId, AccionAuditoria.IniciarSesion, Entidad, usuarioId.ToString(), string.Empty));

    public Task RegistrarInicioFallidoAsync(string email, Guid? usuarioId, string motivo)
        => GuardarAsync(new RegistroAuditoria(
            usuarioId,
            null,
            AccionAuditoria.InicioSesionFallido,
            Entidad,
            usuarioId?.ToString() ?? Recortar(email),
            $"{motivo} Email: {Recortar(email)}"));

    public Task RegistrarCierreAsync(Guid usuarioId)
        => GuardarAsync(new RegistroAuditoria(
            usuarioId, tenantContext.EmpresaId, AccionAuditoria.CerrarSesion, Entidad, usuarioId.ToString(), string.Empty));

    private static string Recortar(string email)
    {
        var limpio = string.IsNullOrWhiteSpace(email) ? "(vacío)" : email.Trim();

        return limpio.Length > 100 ? limpio[..100] : limpio;
    }

    private Task GuardarAsync(RegistroAuditoria registro)
    {
        context.RegistrosAuditoria.Add(registro);

        return context.SaveChangesAsync();
    }
}
