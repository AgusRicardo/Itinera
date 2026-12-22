namespace Itinera.Application.Common.Exceptions;

public sealed class PuntoVentaNoEncontradoException(object id)
    : NotFoundException("Punto de venta", id);
