using Itinera.Application.Clientes.Dtos;
using Itinera.Domain.Usuarios;

namespace Itinera.Application.Clientes.Mappers;

public static class ClienteMapper
{
    public static ClienteResponse ToResponse(Cliente cliente) => new()
    {
        Id = cliente.Id,
        Nombre = cliente.Nombre,
        Apellido = cliente.Apellido,
        Email = cliente.Email,
        Telefono = cliente.Telefono,
        CategoriaIvaId = cliente.CategoriaIvaId,
        CategoriaIva = cliente.CategoriaIva?.Nombre,
        TipoDocumento = cliente.CategoriaIva?.TipoDocumento,
        NumeroDocumento = cliente.NumeroDocumento,
        Activo = cliente.Activo,
        CantidadPropuestas = cliente.Propuestas.Count,
        UltimaGestion = cliente.Propuestas.Max(propuesta =>
            (DateTime?)(propuesta.FechaModificacion ?? propuesta.FechaCreacion))
    };

    public static List<ClienteResponse> ToResponse(IEnumerable<Cliente> clientes)
        => clientes.Select(ToResponse).ToList();
}
