namespace Itinera.Application.Cobranzas.Dtos;

public sealed record FacturaPendienteDto(
    int ClienteId,
    string Cliente,
    string Email,
    string Telefono,
    DateTime FechaVencimiento,
    decimal Saldo);
