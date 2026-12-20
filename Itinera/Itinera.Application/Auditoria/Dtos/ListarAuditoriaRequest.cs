using Itinera.Application.Common.Paginacion;

namespace Itinera.Application.Auditoria.Dtos;

public sealed class ListarAuditoriaRequest : ListadoRequest
{
    public List<TipoAuditoria> Tipos { get; set; } = [];
    public Guid? UsuarioId { get; set; }

    /// <summary>Junto con <see cref="EntidadId"/>, limita la consulta a la historia de un elemento.</summary>
    public string? Entidad { get; set; }
    public string? EntidadId { get; set; }

    public DateTimeOffset? Desde { get; set; }

    /// <summary>Límite excluido: el comienzo del día siguiente al último que se quiere ver.</summary>
    public DateTimeOffset? Hasta { get; set; }
}
