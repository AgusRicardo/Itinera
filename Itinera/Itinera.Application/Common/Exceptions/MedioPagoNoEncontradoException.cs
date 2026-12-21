namespace Itinera.Application.Common.Exceptions;

public sealed class MedioPagoNoEncontradoException(object id)
    : NotFoundException("Medio de pago", id);
