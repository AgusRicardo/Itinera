namespace Itinera.Application.LetrasComprobante.Dtos;

public sealed class ReglaLetraComprobanteResponse
{
    public int Id { get; set; }
    public string Emisor { get; set; } = string.Empty;
    public string Receptor { get; set; } = string.Empty;
    public string Letra { get; set; } = string.Empty;
}
