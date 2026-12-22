namespace Itinera.Application.Common.Exceptions;

public sealed class CategoriaIvaNoEncontradaException(object id)
    : NotFoundException("Categoría de IVA", id);
