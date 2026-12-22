namespace Itinera.Application.PuntosVenta.Dtos;

public sealed class PuntoVentaResponse
{
    public int Id { get; set; }
    public int Numero { get; set; }
    public string Sistema { get; set; } = string.Empty;
    public string Domicilio { get; set; } = string.Empty;
    public string? NombreFantasia { get; set; }
    public string Actividad { get; set; } = string.Empty;
}
