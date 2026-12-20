using Itinera.Application.Cobranzas.Dtos;
using Itinera.Application.Cobranzas.Interfaces;
using Itinera.Application.Cobranzas.Services;
using Itinera.Domain.Common;
using Itinera.Domain.Facturacion;
using Xunit;

namespace Itinera.UnitTests.Facturacion;

public sealed class CobranzasServiceTests
{
    private static readonly DateTime Hoy = FechaComercial.Hoy();

    [Fact]
    public async Task Clasifica_la_deuda_por_dias_de_atraso_en_los_limites_de_cada_tramo()
    {
        var respuesta = await ObtenerAsync(
            [.. new[] { 0, 1, 30, 31, 60, 61, 90, 91 }.Select(dias => Pendiente(1, dias, 10))], []);

        Assert.Equal([1, 2, 2, 2, 1], respuesta.Antiguedad.Select(tramo => tramo.Facturas));
        Assert.Equal([false, true, true, true, true], respuesta.Antiguedad.Select(tramo => tramo.Vencido));
        Assert.Equal((80m, 70m, 7), (respuesta.PorCobrar, respuesta.Vencido, respuesta.FacturasVencidas));
    }

    [Fact]
    public async Task Ordena_primero_a_quien_mas_debe_vencido()
    {
        var respuesta = await ObtenerAsync(
            [Pendiente(1, -5, 900), Pendiente(2, 10, 100), Pendiente(2, 40, 50), Pendiente(3, 5, 200)],
            [Cobro(2, Hoy.AddDays(-3), 20, Moneda.USD), Cobro(2, Hoy.AddDays(-9), 20, Moneda.USD)]);

        Assert.Equal([3, 2, 1], respuesta.Clientes.Select(deudor => deudor.ClienteId));
        var deudor = respuesta.Clientes[1];
        Assert.Equal((2, 150m, 150m, 40), (deudor.Facturas, deudor.Saldo, deudor.Vencido, deudor.DiasDeAtraso));
        Assert.Equal(Hoy.AddDays(-3), deudor.UltimoPago);
    }

    [Fact]
    public async Task Separa_lo_cobrado_por_mes_y_moneda()
    {
        var mesAnterior = new DateTime(Hoy.Year, Hoy.Month, 1).AddDays(-1);
        var respuesta = await ObtenerAsync([],
        [
            Cobro(1, Hoy, 100, Moneda.USD),
            Cobro(1, Hoy, 50, Moneda.ARS, pesos: 72_500),
            Cobro(1, mesAnterior, 30, Moneda.USD),
            Cobro(1, Hoy.AddYears(-1), 999, Moneda.USD)
        ]);

        var actual = respuesta.Meses[^1];
        Assert.Equal(6, respuesta.Meses.Count);
        Assert.Equal((100m, 50m, 72_500m), (actual.EnDolares, actual.EnPesos, actual.PesosRecibidos));
        Assert.Equal((150m, 30m), (respuesta.CobradoEsteMes, respuesta.CobradoMesAnterior));
        Assert.Equal(180m, respuesta.Meses.Sum(mes => mes.EnDolares + mes.EnPesos));
    }

    [Fact]
    public async Task Sin_pagos_no_informa_dias_promedio()
        => Assert.Null((await ObtenerAsync([], [])).DiasPromedioDeCobro);

    private static Task<CobranzasResponse> ObtenerAsync(List<FacturaPendienteDto> pendientes, List<PagoCobradoDto> pagos)
        => new CobranzasService(new RepositorioFalso(pendientes, pagos)).ObtenerAsync(null);

    private static FacturaPendienteDto Pendiente(int clienteId, int diasDeAtraso, decimal saldo)
        => new(clienteId, $"Cliente {clienteId}", "a@b.com", "1", Hoy.AddDays(-diasDeAtraso), saldo);

    private static PagoCobradoDto Cobro(int clienteId, DateTime fecha, decimal importe, Moneda moneda, decimal? pesos = null)
        => new(clienteId, fecha, fecha.AddDays(-10), importe, moneda, pesos ?? importe);

    private sealed class RepositorioFalso(List<FacturaPendienteDto> pendientes, List<PagoCobradoDto> pagos)
        : ICobranzasRepository
    {
        public Task<List<FacturaPendienteDto>> GetPendientesAsync(int? empleadoId) => Task.FromResult(pendientes);
        public Task<List<PagoCobradoDto>> GetPagosAsync(int? empleadoId) => Task.FromResult(pagos);
        public Task<List<AgenteCobranzaResponse>> GetAgentesAsync() => Task.FromResult(new List<AgenteCobranzaResponse>());
    }
}
