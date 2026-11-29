using Itinera.Application.Rendimiento.Dtos;
using Itinera.Application.Rendimiento.Interfaces;
using Itinera.Application.Rendimiento.Services;
using Itinera.Domain.Common;
using Xunit;

namespace Itinera.UnitTests.Rendimiento;

public sealed class RendimientoServiceTests
{
    private static readonly DateTime Desde = new(2026, 11, 1, 3, 0, 0, DateTimeKind.Utc);
    private static readonly DateTime Hasta = new(2026, 12, 1, 3, 0, 0, DateTimeKind.Utc);
    private readonly RepositorioFalso _repositorio = new();

    public RendimientoServiceTests()
    {
        _repositorio.Agentes.AddRange([new(1, "Lucía Romero", true), new(2, "Martín Sosa", true), new(3, "Ex agente", false)]);
        _repositorio.Propuestas.AddRange(
        [
            new(10, 1, Desde.AddDays(1), EstadoPropuesta.Aceptada),
            new(11, 1, Desde.AddDays(2), EstadoPropuesta.Aceptada),
            new(12, 1, Desde.AddDays(3), EstadoPropuesta.Rechazada),
            new(13, 1, Desde.AddDays(4), EstadoPropuesta.Borrador),
            new(14, 2, Desde.AddDays(5), EstadoPropuesta.Presentada),
            new(15, 2, Desde.AddDays(6), EstadoPropuesta.Eliminada),
            new(5, 2, Desde.AddDays(-3), EstadoPropuesta.Aceptada)
        ]);
        _repositorio.Facturas.AddRange(
        [
            new(10, 1, Desde.AddDays(8), Desde.AddDays(-1), 1000m, 400m, false),
            new(11, 1, Desde.AddDays(9), Desde.AddDays(60), 500m, 0m, false),
            new(5, 2, Desde.AddDays(-2), Desde.AddDays(-1), 700m, 700m, true)
        ]);
        _repositorio.Presentaciones.AddRange([new(10, Desde.AddDays(3)), new(11, Desde.AddDays(3)), new(12, Desde.AddDays(4))]);
    }

    [Fact]
    public async Task Cuenta_las_propuestas_de_cada_agente_por_estado()
    {
        var lucia = (await Obtener()).Agentes.Single(agente => agente.EmpleadoId == 1);
        var martin = (await Obtener()).Agentes.Single(agente => agente.EmpleadoId == 2);

        Assert.Equal((1, 2, 1, 0), (lucia.Abiertas, lucia.Aceptadas, lucia.Rechazadas, lucia.Canceladas));
        Assert.Equal((1, 0, 0, 1), (martin.Abiertas, martin.Aceptadas, martin.Rechazadas, martin.Canceladas));
    }

    [Fact]
    public async Task La_conversion_es_aceptadas_sobre_respondidas()
    {
        var rendimiento = await Obtener();

        Assert.Equal(66.7m, rendimiento.Actual.Conversion);
        Assert.Null(rendimiento.Agentes.Single(agente => agente.EmpleadoId == 2).Conversion);
    }

    [Fact]
    public async Task Promedia_los_dias_hasta_la_primera_presentacion()
    {
        var lucia = (await Obtener()).Agentes.Single(agente => agente.EmpleadoId == 1);

        Assert.Equal(1.3m, lucia.DiasPromedioPresentacion);
    }

    [Fact]
    public async Task Vendido_y_saldo_no_cuentan_facturas_anuladas()
    {
        var rendimiento = await Obtener();

        Assert.Equal(1500m, rendimiento.Actual.Vendido);
        Assert.Equal(400m, rendimiento.Actual.SaldoPorCobrar);
        Assert.Equal(1, rendimiento.Actual.FacturasVencidas);
        Assert.Equal(0m, rendimiento.Anterior.Vendido);
    }

    [Fact]
    public async Task El_embudo_sigue_las_propuestas_del_periodo()
    {
        var embudo = (await Obtener()).Embudo;

        Assert.Equal((6, 4, 3, 2, 2), (embudo.Creadas, embudo.Presentadas, embudo.Respondidas, embudo.Aceptadas, embudo.Facturadas));
    }

    [Fact]
    public async Task Compara_con_el_periodo_anterior_de_igual_duracion()
    {
        var anterior = (await Obtener()).Anterior;

        Assert.Equal(1, anterior.PropuestasCreadas);
        Assert.Equal(100m, anterior.Conversion);
    }

    [Fact]
    public async Task Oculta_agentes_inactivos_sin_movimientos_pero_los_ofrece_en_el_filtro()
    {
        var rendimiento = await Obtener();

        Assert.DoesNotContain(rendimiento.Agentes, agente => agente.EmpleadoId == 3);
        Assert.Contains(rendimiento.Empleados, agente => agente.Id == 3);
    }

    [Fact]
    public async Task Filtrar_por_agente_muestra_solo_ese_agente()
    {
        var rendimiento = await Obtener(empleadoId: 2);

        Assert.Equal([2], rendimiento.Agentes.Select(agente => agente.EmpleadoId));
        Assert.Equal(3, rendimiento.Empleados.Count);
    }

    [Fact]
    public async Task Rechaza_un_periodo_invertido()
    {
        await Assert.ThrowsAsync<ArgumentException>(() => new RendimientoService(_repositorio)
            .ObtenerAsync(new RendimientoEquipoRequest { Desde = Hasta, Hasta = Desde }));
    }

    private Task<RendimientoEquipoResponse> Obtener(int? empleadoId = null)
        => new RendimientoService(_repositorio).ObtenerAsync(
            new RendimientoEquipoRequest { Desde = Desde, Hasta = Hasta, EmpleadoId = empleadoId });

    private sealed class RepositorioFalso : IRendimientoRepository
    {
        public List<AgenteRendimientoDto> Agentes { get; } = [];
        public List<PropuestaRendimientoDto> Propuestas { get; } = [];
        public List<FacturaRendimientoDto> Facturas { get; } = [];
        public List<PresentacionRendimientoDto> Presentaciones { get; } = [];

        public Task<List<AgenteRendimientoDto>> GetAgentesAsync() => Task.FromResult(Agentes);

        public Task<List<PropuestaRendimientoDto>> GetPropuestasAsync(DateTime desde, DateTime hasta, int? empleadoId)
            => Task.FromResult(Propuestas
                .Where(propuesta => propuesta.FechaCreacion >= desde && propuesta.FechaCreacion < hasta)
                .Where(propuesta => empleadoId == null || propuesta.EmpleadoId == empleadoId)
                .ToList());

        public Task<List<FacturaRendimientoDto>> GetFacturasAsync(int? empleadoId)
            => Task.FromResult(Facturas.Where(factura => empleadoId == null || factura.EmpleadoId == empleadoId).ToList());

        public Task<List<PresentacionRendimientoDto>> GetPresentacionesAsync(IReadOnlyCollection<int> propuestaIds)
            => Task.FromResult(Presentaciones.Where(presentacion => propuestaIds.Contains(presentacion.PropuestaId)).ToList());
    }
}
