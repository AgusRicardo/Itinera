namespace Itinera.Application.Facturacion.Dtos;

/// <summary>La letra que llevará la factura de una propuesta y de dónde sale.</summary>
public sealed class LetraFacturaResponse
{
    public string Emisor { get; set; } = string.Empty;
    public string Receptor { get; set; } = string.Empty;
    public string Letra { get; set; } = string.Empty;
}
