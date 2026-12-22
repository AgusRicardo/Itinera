using Itinera.Application.Common.Paginacion;
using Itinera.Application.Common.Exceptions;
using Itinera.Application.Empresas.Dtos;
using Itinera.Application.Empresas.Interfaces;
using Itinera.Application.Empresas.Services;
using Itinera.Application.CategoriasIva.Interfaces;
using Itinera.Application.LetrasComprobante.Interfaces;
using Itinera.Domain.Facturacion;
using Itinera.UnitTests.Common;
using Xunit;
using EmpresaEntidad = Itinera.Domain.Empresa.Empresa;

namespace Itinera.UnitTests.Empresas;

public class EmpresaServiceTests
{
    private readonly CategoriaIvaRepositoryFake _categoriasIva = new();
    private readonly ReglaLetraComprobanteRepositoryFake _reglasLetra = new();

    [Fact]
    public async Task CrearAsync_persiste_y_devuelve_la_empresa()
    {
        var repositorio = new EmpresaRepositoryFake();
        var servicio = new EmpresaService(repositorio, _categoriasIva, _reglasLetra, new UnidadDeTrabajoFake());

        var response = await servicio.CrearAsync(new CrearEmpresaRequest
        {
            RazonSocial = "Viajes SA",
            CUIT = "30-12345678-9",
            Telefono = "1122334455"
        });

        Assert.True(response.Id > 0);
        Assert.Equal("Viajes SA", response.RazonSocial);
        Assert.Equal("30-12345678-9", response.CUIT);
        Assert.True(response.Activo);
        Assert.Single(repositorio.Empresas);
        Assert.Equal(
            ["1 Responsable Inscripto A", "4 Sujeto Exento B", "5 Consumidor Final B"],
            _categoriasIva.Categorias.Select(c => $"{c.CodigoArca} {c.Nombre} {c.LetraComprobante}"));
        Assert.All(_categoriasIva.Categorias, categoria => Assert.Equal(response.Id, categoria.EmpresaId));
        Assert.Equal(66, _reglasLetra.Reglas.Count);
        Assert.All(_reglasLetra.Reglas, regla => Assert.Equal(response.Id, regla.EmpresaId));
    }

    [Fact]
    public async Task No_permite_dos_empresas_con_el_mismo_CUIT()
    {
        var servicio = new EmpresaService(new EmpresaRepositoryFake(), _categoriasIva, _reglasLetra, new UnidadDeTrabajoFake());
        var creada = await servicio.CrearAsync(new CrearEmpresaRequest { RazonSocial = "Viajes SA", CUIT = "30-12345678-9" });
        await servicio.CrearAsync(new CrearEmpresaRequest { RazonSocial = "Otra SA", CUIT = "30-98765432-1" });

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            servicio.CrearAsync(new CrearEmpresaRequest { RazonSocial = "Copia SA", CUIT = "30123456789" }));
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            servicio.ActualizarAsync(creada.Id, new ActualizarEmpresaRequest { RazonSocial = "Viajes SA", CUIT = "30-98765432-1" }));
        await servicio.ActualizarAsync(creada.Id, new ActualizarEmpresaRequest { RazonSocial = "Viajes SRL", CUIT = "30-12345678-9" });
    }

    [Fact]
    public async Task ObtenerPorIdAsync_de_una_empresa_inexistente_lanza_excepcion()
    {
        var servicio = new EmpresaService(new EmpresaRepositoryFake(), _categoriasIva, _reglasLetra, new UnidadDeTrabajoFake());

        await Assert.ThrowsAsync<EmpresaNoEncontradaException>(
            () => servicio.ObtenerPorIdAsync(99));
    }

    [Fact]
    public async Task ActualizarAsync_cambia_los_datos()
    {
        var repositorio = new EmpresaRepositoryFake();
        var servicio = new EmpresaService(repositorio, _categoriasIva, _reglasLetra, new UnidadDeTrabajoFake());
        var creada = await servicio.CrearAsync(new CrearEmpresaRequest
        {
            RazonSocial = "Viajes SA",
            CUIT = "30-12345678-9",
            Telefono = "1122334455"
        });

        var response = await servicio.ActualizarAsync(creada.Id, new ActualizarEmpresaRequest
        {
            RazonSocial = "Turismo SA",
            CUIT = "30-98765432-1",
            Telefono = "1199887766"
        });

        Assert.Equal("Turismo SA", response.RazonSocial);
        Assert.Equal("30-98765432-1", response.CUIT);
    }

    [Fact]
    public async Task EliminarAsync_desactiva_la_empresa()
    {
        var repositorio = new EmpresaRepositoryFake();
        var servicio = new EmpresaService(repositorio, _categoriasIva, _reglasLetra, new UnidadDeTrabajoFake());
        var creada = await servicio.CrearAsync(new CrearEmpresaRequest
        {
            RazonSocial = "Viajes SA",
            CUIT = "30-12345678-9",
            Telefono = "1122334455"
        });

        await servicio.EliminarAsync(creada.Id);

        Assert.False(repositorio.Empresas.Single().Activo);
    }

    [Fact]
    public async Task ObtenerTodosAsync_devuelve_las_empresas_creadas()
    {
        var servicio = new EmpresaService(new EmpresaRepositoryFake(), _categoriasIva, _reglasLetra, new UnidadDeTrabajoFake());
        await servicio.CrearAsync(new CrearEmpresaRequest { RazonSocial = "Viajes SA", CUIT = "30-12345678-9" });
        await servicio.CrearAsync(new CrearEmpresaRequest { RazonSocial = "Turismo SA", CUIT = "30-98765432-1" });

        var response = await servicio.ObtenerTodosAsync();

        Assert.Equal(2, response.Count);
    }

    private sealed class CategoriaIvaRepositoryFake : ICategoriaIvaRepository
    {
        public List<CategoriaIva> Categorias { get; } = new();

        public Task AddAsync(CategoriaIva categoria) => AddRangeAsync([categoria]);

        public Task AddRangeAsync(IEnumerable<CategoriaIva> categorias)
        {
            Categorias.AddRange(categorias);
            return Task.CompletedTask;
        }

        public Task<CategoriaIva?> GetByIdAsync(int id) => throw new NotSupportedException();
        public Task<List<CategoriaIva>> GetAllAsync() => throw new NotSupportedException();
        public Task<bool> ExisteCodigoAsync(int codigoArca, int? idExcluido) => throw new NotSupportedException();
        public Task UpdateAsync(CategoriaIva categoria) => throw new NotSupportedException();
        public Task<Pagina<CategoriaIva>> GetPaginaAsync(ListadoRequest filtro) => throw new NotSupportedException();
        public Task<List<CategoriaIva>> GetFiltradosAsync(ListadoRequest filtro, int maximo) => throw new NotSupportedException();
    }

    private sealed class ReglaLetraComprobanteRepositoryFake : IReglaLetraComprobanteRepository
    {
        public List<ReglaLetraComprobante> Reglas { get; } = new();

        public Task AddAsync(ReglaLetraComprobante regla) => AddRangeAsync([regla]);

        public Task AddRangeAsync(IEnumerable<ReglaLetraComprobante> reglas)
        {
            Reglas.AddRange(reglas);
            return Task.CompletedTask;
        }

        public Task<ReglaLetraComprobante?> GetByIdAsync(int id) => throw new NotSupportedException();
        public Task<ReglaLetraComprobante?> BuscarAsync(string emisor, string receptor) => throw new NotSupportedException();
        public Task<bool> ExisteAsync(string emisor, string receptor, int? idExcluido) => throw new NotSupportedException();
        public Task UpdateAsync(ReglaLetraComprobante regla) => throw new NotSupportedException();
        public Task<Pagina<ReglaLetraComprobante>> GetPaginaAsync(ListadoRequest filtro) => throw new NotSupportedException();
        public Task<List<ReglaLetraComprobante>> GetFiltradosAsync(ListadoRequest filtro, int maximo) => throw new NotSupportedException();
    }

    private sealed class EmpresaRepositoryFake : IEmpresaRepository
    {
        private int _ultimoId;

        public List<EmpresaEntidad> Empresas { get; } = new();

        public Task AddAsync(EmpresaEntidad empresa)
        {
            _ultimoId++;
            typeof(EmpresaEntidad).GetProperty(nameof(EmpresaEntidad.Id))!.SetValue(empresa, _ultimoId);
            Empresas.Add(empresa);
            return Task.CompletedTask;
        }

        public Task<Pagina<EmpresaEntidad>> GetPaginaAsync(ListadoActivableRequest filtro) => throw new NotSupportedException();

        public Task<List<EmpresaEntidad>> GetFiltradosAsync(ListadoActivableRequest filtro, int maximo) => throw new NotSupportedException();
        public Task<EmpresaEntidad?> GetByIdConInactivasAsync(int id) => GetByIdAsync(id);

        public Task<EmpresaEntidad?> GetByIdAsync(int id)
            => Task.FromResult(Empresas.FirstOrDefault(e => e.Id == id));

        public Task<List<EmpresaEntidad>> GetAllConInactivasAsync()
            => Task.FromResult(Empresas.ToList());

        public Task<bool> ExisteCuitAsync(string cuit, int? idExcluido)
            => Task.FromResult(Empresas.Any(e => e.CUIT.Replace("-", "") == cuit.Replace("-", "") && e.Id != idExcluido));

        public Task UpdateAsync(EmpresaEntidad empresa) => Task.CompletedTask;

        public Task DeleteAsync(EmpresaEntidad empresa) => Task.CompletedTask;
    }
}
