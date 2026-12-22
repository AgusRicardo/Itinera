namespace Itinera.Application.Common.Exceptions;

public sealed class PagoNoEncontradoException(object id)
    : NotFoundException("Pago", id);
