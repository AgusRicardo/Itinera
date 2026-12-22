namespace Itinera.Application.Common.Exceptions;

public sealed class ReglaLetraComprobanteNoEncontradaException(object id)
    : NotFoundException("Letra por emisor y receptor", id);
