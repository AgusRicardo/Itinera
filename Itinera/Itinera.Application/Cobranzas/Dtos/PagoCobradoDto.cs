using Itinera.Domain.Facturacion;

namespace Itinera.Application.Cobranzas.Dtos;

public sealed record PagoCobradoDto(
    int ClienteId,
    DateTime Fecha,
    DateTime FechaEmisionFactura,
    decimal Importe,
    Moneda Moneda,
    decimal ImporteRecibido);
