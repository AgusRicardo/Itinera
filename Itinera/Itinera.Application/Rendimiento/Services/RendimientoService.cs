using Itinera.Application.Rendimiento.Dtos;
using Itinera.Application.Rendimiento.Interfaces;
using Itinera.Domain.Common;

namespace Itinera.Application.Rendimiento.Services;

/// <summary>
/// Rendimiento del equipo: cuenta las propuestas creadas en el período por agente y estado,
/// y lo facturado y cobrado a partir de sus facturas.
/// </summary>
public sealed class RendimientoService(IRendimientoRepository repository) : IRendimientoService
{
    private static readonly EstadoPropuesta[] Abiertas = [EstadoPropuesta.Borrador, EstadoPropuesta.Presentada];
    private static readonly EstadoPropuesta[] Respondidas = [EstadoPropuesta.Aceptada, EstadoPropuesta.Rechazada];

    public async Task<RendimientoEquipoResponse> ObtenerAsync(RendimientoEquipoRequest request)
    {
        var desde = request.Desde.UtcDateTime;
        var hasta = request.Hasta.UtcDateTime;
        if (hasta <= desde)
            throw new ArgumentException("El fin del período debe ser posterior al inicio.");

        var desdeAnterior = desde - (hasta - desde);
        var agentes = await repository.GetAgentesAsync();
        var propuestas = await repository.GetPropuestasAsync(desde, hasta, request.EmpleadoId);
        var anteriores = await repository.GetPropuestasAsync(desdeAnterior, desde, request.EmpleadoId);
        var facturas = (await repository.GetFacturasAsync(request.EmpleadoId)).Where(factura => !factura.Anulada).ToList();
        var presentaciones = (await repository.GetPresentacionesAsync(propuestas.Select(propuesta => propuesta.Id).ToList()))
            .ToDictionary(presentacion => presentacion.PropuestaId, presentacion => presentacion.Fecha);

        var delPeriodo = facturas.Where(factura => EstaEn(factura.FechaEmision, desde, hasta)).ToList();
        var facturadas = facturas.Select(factura => factura.PropuestaId).ToHashSet();

        return new RendimientoEquipoResponse
        {
            Actual = Indicadores(propuestas, delPeriodo, facturas),
            Anterior = Indicadores(anteriores, facturas.Where(factura => EstaEn(factura.FechaEmision, desdeAnterior, desde)).ToList(), []),
            Embudo = new EmbudoRendimientoResponse
            {
                Creadas = propuestas.Count,
                Presentadas = propuestas.Count(propuesta =>
                    presentaciones.ContainsKey(propuesta.Id) || propuesta.Estado is not (EstadoPropuesta.Borrador or EstadoPropuesta.Eliminada)),
                Respondidas = propuestas.Count(propuesta => Respondidas.Contains(propuesta.Estado)),
                Aceptadas = propuestas.Count(propuesta => propuesta.Estado == EstadoPropuesta.Aceptada),
                Facturadas = propuestas.Count(propuesta => facturadas.Contains(propuesta.Id))
            },
            Agentes = agentes
                .Where(agente => request.EmpleadoId is null || agente.Id == request.EmpleadoId)
                .Select(agente => Agente(agente, propuestas, delPeriodo, facturas, presentaciones))
                .Where(agente => agentes.First(dato => dato.Id == agente.EmpleadoId).Activo
                    || agente.Borradores + agente.Presentadas + agente.Aceptadas + agente.Rechazadas + agente.Canceladas > 0
                    || agente.PorCobrar > 0)
                .OrderByDescending(agente => agente.Vendido)
                .ThenBy(agente => agente.Nombre)
                .ToList(),
            Empleados = agentes
                .Select(agente => new AgenteRendimientoResponse(agente.Id, agente.Nombre))
                .OrderBy(agente => agente.Nombre)
                .ToList()
        };
    }

    private static IndicadoresRendimientoResponse Indicadores(
        List<PropuestaRendimientoDto> propuestas,
        List<FacturaRendimientoDto> emitidas,
        List<FacturaRendimientoDto> conSaldo)
    {
        var hoy = FechaComercial.Hoy();

        return new IndicadoresRendimientoResponse
        {
            PropuestasCreadas = propuestas.Count,
            Conversion = Conversion(propuestas),
            Vendido = emitidas.Sum(factura => factura.ImporteTotal),
            SaldoPorCobrar = conSaldo.Sum(factura => factura.SaldoPendiente),
            FacturasVencidas = conSaldo.Count(factura => factura.SaldoPendiente > 0 && factura.FechaVencimiento.Date < hoy)
        };
    }

    private static RendimientoAgenteResponse Agente(
        AgenteRendimientoDto agente,
        List<PropuestaRendimientoDto> propuestas,
        List<FacturaRendimientoDto> emitidas,
        List<FacturaRendimientoDto> facturas,
        Dictionary<int, DateTime> presentaciones)
    {
        var propias = propuestas.Where(propuesta => propuesta.EmpleadoId == agente.Id).ToList();
        var dias = propias
            .Where(propuesta => presentaciones.ContainsKey(propuesta.Id))
            .Select(propuesta => (decimal)(presentaciones[propuesta.Id] - propuesta.FechaCreacion).TotalDays)
            .ToList();

        return new RendimientoAgenteResponse
        {
            EmpleadoId = agente.Id,
            Nombre = agente.Nombre,
            Borradores = Contar(propias, EstadoPropuesta.Borrador),
            Presentadas = Contar(propias, EstadoPropuesta.Presentada),
            Abiertas = propias.Count(propuesta => Abiertas.Contains(propuesta.Estado)),
            Aceptadas = Contar(propias, EstadoPropuesta.Aceptada),
            Rechazadas = Contar(propias, EstadoPropuesta.Rechazada),
            Canceladas = Contar(propias, EstadoPropuesta.Eliminada),
            Conversion = Conversion(propias),
            Vendido = emitidas.Where(factura => factura.EmpleadoId == agente.Id).Sum(factura => factura.ImporteTotal),
            DiasPromedioPresentacion = dias.Count == 0 ? null : Math.Round(dias.Average(), 1),
            PorCobrar = facturas.Where(factura => factura.EmpleadoId == agente.Id).Sum(factura => factura.SaldoPendiente)
        };
    }

    /// <summary>Aceptadas sobre las que el cliente ya respondió; sin respuestas no hay conversión.</summary>
    private static decimal? Conversion(List<PropuestaRendimientoDto> propuestas)
    {
        var respondidas = propuestas.Count(propuesta => Respondidas.Contains(propuesta.Estado));

        return respondidas == 0
            ? null
            : Math.Round(100m * Contar(propuestas, EstadoPropuesta.Aceptada) / respondidas, 1);
    }

    private static int Contar(List<PropuestaRendimientoDto> propuestas, EstadoPropuesta estado)
        => propuestas.Count(propuesta => propuesta.Estado == estado);

    private static bool EstaEn(DateTime fecha, DateTime desde, DateTime hasta)
        => fecha >= desde && fecha < hasta;
}
