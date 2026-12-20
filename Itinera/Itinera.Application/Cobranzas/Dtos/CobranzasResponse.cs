namespace Itinera.Application.Cobranzas.Dtos;

/// <summary>Todos los importes están en dólares, salvo <see cref="CobroMensualResponse.PesosRecibidos"/>.</summary>
public sealed class CobranzasResponse
{
    public decimal PorCobrar { get; set; }
    public decimal Vencido { get; set; }
    public int FacturasVencidas { get; set; }
    public decimal CobradoEsteMes { get; set; }
    public decimal CobradoMesAnterior { get; set; }

    /// <summary>Promedio entre la emisión y cada pago, ponderado por importe. Vacío si no hubo pagos.</summary>
    public decimal? DiasPromedioDeCobro { get; set; }

    public List<TramoDeudaResponse> Antiguedad { get; set; } = [];
    public List<CobroMensualResponse> Meses { get; set; } = [];
    public List<DeudorResponse> Clientes { get; set; } = [];
    public List<AgenteCobranzaResponse> Empleados { get; set; } = [];
}

public sealed record TramoDeudaResponse(string Tramo, bool Vencido, decimal Importe, int Facturas);

public sealed record CobroMensualResponse(DateOnly Mes, decimal EnDolares, decimal EnPesos, decimal PesosRecibidos);

public sealed record AgenteCobranzaResponse(int Id, string Nombre);

public sealed class DeudorResponse
{
    public int ClienteId { get; set; }
    public string Cliente { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public int Facturas { get; set; }
    public decimal Saldo { get; set; }
    public decimal Vencido { get; set; }
    public int DiasDeAtraso { get; set; }
    public DateTime? UltimoPago { get; set; }
}
