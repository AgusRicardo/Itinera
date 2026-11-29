namespace Itinera.Application.Rendimiento.Dtos;

public sealed class RendimientoEquipoRequest
{
    public DateTimeOffset Desde { get; set; }

    /// <summary>Límite excluido: el comienzo del día siguiente al último que se quiere ver.</summary>
    public DateTimeOffset Hasta { get; set; }

    public int? EmpleadoId { get; set; }
}
