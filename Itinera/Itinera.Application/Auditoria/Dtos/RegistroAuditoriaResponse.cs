namespace Itinera.Application.Auditoria.Dtos;

public sealed class RegistroAuditoriaResponse
{
    public int Id { get; set; }
    public DateTime Fecha { get; set; }
    public string Usuario { get; set; } = string.Empty;
    public string Accion { get; set; } = string.Empty;

    /// <summary>Código del tipo de elemento, para pedir su historia.</summary>
    public string Entidad { get; set; } = string.Empty;
    public string EntidadId { get; set; } = string.Empty;

    /// <summary>Elemento afectado como lo conoce el usuario, por ejemplo «Factura FAC-000120».</summary>
    public string Elemento { get; set; } = string.Empty;
    public string Detalle { get; set; } = string.Empty;
}
