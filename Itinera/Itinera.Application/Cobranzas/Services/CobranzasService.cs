using Itinera.Application.Cobranzas.Dtos;
using Itinera.Application.Cobranzas.Interfaces;
using Itinera.Domain.Common;
using Itinera.Domain.Facturacion;

namespace Itinera.Application.Cobranzas.Services;

/// <summary>
/// Cuánto se debe, hace cuánto y a quién conviene reclamar primero, y cómo viene la cobranza en cada moneda.
/// </summary>
public sealed class CobranzasService(ICobranzasRepository repository) : ICobranzasService
{
    private const int MesesDelGrafico = 6;

    private static readonly (string Nombre, int Desde, int Hasta)[] Tramos =
    [
        ("Por vencer", int.MinValue, 0),
        ("1 a 30 días", 1, 30),
        ("31 a 60 días", 31, 60),
        ("61 a 90 días", 61, 90),
        ("Más de 90 días", 91, int.MaxValue)
    ];

    public async Task<CobranzasResponse> ObtenerAsync(int? empleadoId)
    {
        var pendientes = await repository.GetPendientesAsync(empleadoId);
        var pagos = await repository.GetPagosAsync(empleadoId);
        var hoy = DateOnly.FromDateTime(FechaComercial.Hoy());
        var esteMes = new DateOnly(hoy.Year, hoy.Month, 1);
        var vencidas = pendientes.Where(factura => DiasDeAtraso(factura, hoy) > 0).ToList();
        var meses = Enumerable.Range(0, MesesDelGrafico)
            .Select(indice => esteMes.AddMonths(indice - MesesDelGrafico + 1))
            .ToList();
        var recientes = pagos.Where(pago => MesDe(pago) >= meses[0]).ToList();

        return new CobranzasResponse
        {
            PorCobrar = pendientes.Sum(factura => factura.Saldo),
            Vencido = vencidas.Sum(factura => factura.Saldo),
            FacturasVencidas = vencidas.Count,
            CobradoEsteMes = CobradoEn(pagos, esteMes),
            CobradoMesAnterior = CobradoEn(pagos, esteMes.AddMonths(-1)),
            DiasPromedioDeCobro = PromediarDias(recientes),
            Antiguedad = Tramos.Select(tramo => ArmarTramo(tramo, pendientes, hoy)).ToList(),
            Meses = meses.Select(mes => ArmarMes(mes, recientes)).ToList(),
            Clientes = ArmarDeudores(pendientes, pagos, hoy),
            Empleados = await repository.GetAgentesAsync()
        };
    }

    private static int DiasDeAtraso(FacturaPendienteDto factura, DateOnly hoy)
        => hoy.DayNumber - DateOnly.FromDateTime(factura.FechaVencimiento).DayNumber;

    private static DateOnly MesDe(PagoCobradoDto pago) => new(pago.Fecha.Year, pago.Fecha.Month, 1);

    private static decimal CobradoEn(List<PagoCobradoDto> pagos, DateOnly mes)
        => pagos.Where(pago => MesDe(pago) == mes).Sum(pago => pago.Importe);

    private static decimal? PromediarDias(List<PagoCobradoDto> pagos)
    {
        var total = pagos.Sum(pago => pago.Importe);

        return total == 0
            ? null
            : Math.Round(pagos.Sum(pago => pago.Importe * DiasHastaElPago(pago)) / total, 0);
    }

    private static int DiasHastaElPago(PagoCobradoDto pago)
        => Math.Max(0, (pago.Fecha.Date - FechaComercial.Desde(pago.FechaEmisionFactura)).Days);

    private static TramoDeudaResponse ArmarTramo(
        (string Nombre, int Desde, int Hasta) tramo,
        List<FacturaPendienteDto> pendientes,
        DateOnly hoy)
    {
        var facturas = pendientes
            .Where(factura => DiasDeAtraso(factura, hoy) is var dias && dias >= tramo.Desde && dias <= tramo.Hasta)
            .ToList();

        return new TramoDeudaResponse(
            tramo.Nombre, tramo.Desde > 0, facturas.Sum(factura => factura.Saldo), facturas.Count);
    }

    private static CobroMensualResponse ArmarMes(DateOnly mes, List<PagoCobradoDto> pagos)
    {
        var delMes = pagos.Where(pago => MesDe(pago) == mes).ToLookup(pago => pago.Moneda);

        return new CobroMensualResponse(
            mes,
            delMes[Moneda.USD].Sum(pago => pago.Importe),
            delMes[Moneda.ARS].Sum(pago => pago.Importe),
            delMes[Moneda.ARS].Sum(pago => pago.ImporteRecibido));
    }

    private static List<DeudorResponse> ArmarDeudores(
        List<FacturaPendienteDto> pendientes,
        List<PagoCobradoDto> pagos,
        DateOnly hoy)
    {
        var ultimosPagos = pagos
            .GroupBy(pago => pago.ClienteId)
            .ToDictionary(grupo => grupo.Key, grupo => grupo.Max(pago => pago.Fecha));

        return pendientes
            .GroupBy(factura => factura.ClienteId)
            .Select(grupo => new DeudorResponse
            {
                ClienteId = grupo.Key,
                Cliente = grupo.First().Cliente,
                Email = grupo.First().Email,
                Telefono = grupo.First().Telefono,
                Facturas = grupo.Count(),
                Saldo = grupo.Sum(factura => factura.Saldo),
                Vencido = grupo.Where(factura => DiasDeAtraso(factura, hoy) > 0).Sum(factura => factura.Saldo),
                DiasDeAtraso = Math.Max(0, grupo.Max(factura => DiasDeAtraso(factura, hoy))),
                UltimoPago = ultimosPagos.TryGetValue(grupo.Key, out var fecha) ? fecha : null
            })
            .OrderByDescending(deudor => deudor.Vencido)
            .ThenByDescending(deudor => deudor.Saldo)
            .ThenBy(deudor => deudor.Cliente)
            .ToList();
    }
}
