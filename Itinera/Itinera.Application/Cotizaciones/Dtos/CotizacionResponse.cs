namespace Itinera.Application.Cotizaciones.Dtos;

public sealed record CotizacionResponse(
    int Id,
    DateOnly Fecha,
    decimal Valor,
    DateTime FechaRegistro,
    string? RegistradoPor);
