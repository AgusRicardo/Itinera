using Itinera.Application.Common.Paginacion;
using Itinera.Application.Cotizaciones.Dtos;
using Itinera.Application.Cotizaciones.Services;
using Itinera.Domain.Common;
using Itinera.Infrastructure.Persistence;
using Itinera.Infrastructure.Persistence.Repositories.Dominio;
using Itinera.UnitTests.Common;
using Microsoft.EntityFrameworkCore;
using Xunit;
using EmpresaEntidad = Itinera.Domain.Empresa.Empresa;

namespace Itinera.UnitTests.Integration;

[Collection("PostgreSQL")]
[Trait("Category", "Integration")]
public sealed class CotizacionYCobranzasTests(PostgresFixture fixture)
{
    private static readonly DateOnly Hoy = DateOnly.FromDateTime(FechaComercial.Hoy());

    [Fact]
    public async Task Rige_la_ultima_cargada_hasta_la_fecha_y_solo_para_su_empresa()
    {
        var (una, otra) = (await CrearEmpresaAsync(), await CrearEmpresaAsync());
        await RegistrarAsync(una, Hoy.AddDays(-10), 1400);
        await RegistrarAsync(una, Hoy.AddDays(-2), 1450);

        Assert.Null(await VigenteAsync(una, Hoy.AddDays(-11)));
        Assert.Equal(1400, await VigenteAsync(una, Hoy.AddDays(-3)));
        Assert.Equal(1450, await VigenteAsync(una, Hoy));
        Assert.Null(await VigenteAsync(otra, Hoy));
    }

    [Fact]
    public async Task Cargar_dos_veces_el_mismo_dia_guarda_las_dos_y_rige_la_ultima()
    {
        var empresa = await CrearEmpresaAsync();
        var primera = await RegistrarAsync(empresa, Hoy, 1400);
        var segunda = await RegistrarAsync(empresa, Hoy, 1460.5m);

        await using var contexto = fixture.CrearContextoConEmpresa(empresa);
        var pagina = await new CotizacionRepository(contexto).GetPaginaAsync(new ListadoRequest());

        Assert.NotEqual(primera.Id, segunda.Id);
        Assert.True(segunda.FechaRegistro >= primera.FechaRegistro);
        Assert.Equal(2, pagina.Total);
        Assert.Equal([1460.5m, 1400m], pagina.Elementos.Select(cotizacion => cotizacion.Valor));
        Assert.All(pagina.Elementos, cotizacion => Assert.Equal("Laura Gómez", cotizacion.RegistradoPor));
        Assert.Equal(1460.5m, await VigenteAsync(empresa, Hoy));
    }

    [Fact]
    public async Task Las_consultas_de_cobranzas_se_traducen_a_sql()
    {
        await using var contexto = fixture.CrearContextoConEmpresa(await CrearEmpresaAsync());
        var repositorio = new CobranzasRepository(contexto);

        Assert.Empty(await repositorio.GetPendientesAsync(1));
        Assert.Empty(await repositorio.GetPagosAsync(null));
        Assert.Empty(await repositorio.GetAgentesAsync());
    }

    private async Task<int> CrearEmpresaAsync()
    {
        await using var contexto = fixture.CrearContexto();
        var empresa = new EmpresaEntidad("Agencia", Random.Shared.NextInt64(10_000_000_000, 99_999_999_999).ToString(), "1");
        contexto.Empresas.Add(empresa);
        await contexto.SaveChangesAsync();

        return empresa.Id;
    }

    private async Task<CotizacionResponse> RegistrarAsync(int empresaId, DateOnly fecha, decimal valor)
    {
        await using var contexto = fixture.CrearContextoConEmpresa(empresaId);

        return await CrearServicio(contexto, empresaId)
            .RegistrarAsync(new RegistrarCotizacionRequest { Fecha = fecha, Valor = valor });
    }

    private async Task<decimal?> VigenteAsync(int empresaId, DateOnly fecha)
    {
        await using var contexto = fixture.CrearContextoConEmpresa(empresaId);

        return (await CrearServicio(contexto, empresaId).ObtenerVigenteAsync(fecha))?.Valor;
    }

    private static CotizacionService CrearServicio(AppDbContext contexto, int empresaId)
        => new(new CotizacionRepository(contexto), new TenantContextFake { EmpresaId = empresaId }, new UsuarioActual());

    private sealed class UsuarioActual : Itinera.Application.Common.Interfaces.ICurrentUserService
    {
        public Guid? UsuarioId => null;
        public string? Nombre => "Laura Gómez";
        public bool TienePermiso(string codigoPermiso) => true;
    }
}
