namespace Itinera.Application.Rendimiento.Dtos;

public sealed class RendimientoEquipoResponse
{
    public IndicadoresRendimientoResponse Actual { get; set; } = new();

    /// <summary>Mismos indicadores para el período anterior de igual duración.</summary>
    public IndicadoresRendimientoResponse Anterior { get; set; } = new();

    public EmbudoRendimientoResponse Embudo { get; set; } = new();
    public List<RendimientoAgenteResponse> Agentes { get; set; } = [];

    /// <summary>Todos los agentes de la empresa, para el filtro.</summary>
    public List<AgenteRendimientoResponse> Empleados { get; set; } = [];
}

public sealed class IndicadoresRendimientoResponse
{
    public int PropuestasCreadas { get; set; }
    public decimal? Conversion { get; set; }
    public decimal Vendido { get; set; }
    public decimal SaldoPorCobrar { get; set; }
    public int FacturasVencidas { get; set; }
}

public sealed class EmbudoRendimientoResponse
{
    public int Creadas { get; set; }
    public int Presentadas { get; set; }
    public int Respondidas { get; set; }
    public int Aceptadas { get; set; }
    public int Facturadas { get; set; }
}

public sealed class RendimientoAgenteResponse
{
    public int EmpleadoId { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int Borradores { get; set; }
    public int Presentadas { get; set; }
    public int Abiertas { get; set; }
    public int Aceptadas { get; set; }
    public int Rechazadas { get; set; }
    public int Canceladas { get; set; }
    public decimal? Conversion { get; set; }
    public decimal Vendido { get; set; }
    public decimal? DiasPromedioPresentacion { get; set; }
    public decimal PorCobrar { get; set; }
}

public sealed record AgenteRendimientoResponse(int Id, string Nombre);
