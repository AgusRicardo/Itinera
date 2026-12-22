using Itinera.Application.Common.Paginacion;
using Itinera.Application.Clientes.Dtos;
using Itinera.Application.Clientes.Interfaces;
using Itinera.Application.Clientes.Services;
using Itinera.Application.Common.Exceptions;
using Itinera.Application.CategoriasIva.Interfaces;
using Itinera.Domain.Common;
using Itinera.Domain.Facturacion;
using Itinera.Domain.Usuarios;
using Itinera.UnitTests.Common;
using Xunit;

namespace Itinera.UnitTests.Clientes;

public class ClienteServiceTests
{
    private const int ResponsableInscripto = 1;
    private const int ConsumidorFinal = 2;

    [Fact]
    public async Task CrearAsync_pide_el_documento_que_corresponde_a_la_categoria()
    {
        var repositorio = new ClienteRepositoryFake();
        var servicio = new ClienteService(repositorio, new TenantContextFake { EmpresaId = 1 }, new EmpresaClienteRepositoryFake(), new CategoriaIvaRepositoryFake());
        CrearClienteRequest Pedido(int categoria, string documento, string email) => new()
        {
            Nombre = "Ana", Apellido = "Gomez", Email = email, CategoriaIvaId = categoria, NumeroDocumento = documento
        };

        var inscripto = await servicio.CrearAsync(Pedido(ResponsableInscripto, "20-12345678-6", "a@correo.com"));
        var final = await servicio.CrearAsync(Pedido(ConsumidorFinal, "30.111.222", "b@correo.com"));

        Assert.Equal(("20123456786", TipoDocumento.Cuit, "Responsable Inscripto"),
            (inscripto.NumeroDocumento, inscripto.TipoDocumento, inscripto.CategoriaIva));
        Assert.Equal(("30111222", TipoDocumento.Dni), (final.NumeroDocumento, final.TipoDocumento));
        await Assert.ThrowsAsync<ArgumentException>(() => servicio.CrearAsync(Pedido(ResponsableInscripto, "20-12345678-9", "c@correo.com")));
        await Assert.ThrowsAsync<ArgumentException>(() => servicio.CrearAsync(Pedido(ResponsableInscripto, "30111222", "c@correo.com")));
        await Assert.ThrowsAsync<ArgumentException>(() => servicio.CrearAsync(Pedido(ConsumidorFinal, "20123456786", "c@correo.com")));
        await Assert.ThrowsAsync<InvalidOperationException>(() => servicio.CrearAsync(Pedido(ConsumidorFinal, "30111222", "c@correo.com")));
        await Assert.ThrowsAsync<CategoriaIvaNoEncontradaException>(() => servicio.CrearAsync(Pedido(99, "30111223", "c@correo.com")));
        Assert.Equal(2, repositorio.Clientes.Count);
    }

    [Fact]
    public async Task ActualizarAsync_sin_categoria_conserva_la_condicion_fiscal()
    {
        var repositorio = new ClienteRepositoryFake();
        var servicio = new ClienteService(repositorio, new TenantContextFake { EmpresaId = 1 }, new EmpresaClienteRepositoryFake(), new CategoriaIvaRepositoryFake());
        var creado = await servicio.CrearAsync(new CrearClienteRequest
        {
            Nombre = "Ana", Apellido = "Gomez", Email = "ana@correo.com", CategoriaIvaId = ConsumidorFinal, NumeroDocumento = "30111222"
        });

        var response = await servicio.ActualizarAsync(creado.Id, new ActualizarClienteRequest
        {
            Nombre = "Ana", Apellido = "Gomez", Email = "ana@correo.com", Activo = true
        });

        Assert.Equal(("30111222", ConsumidorFinal as int?), (response.NumeroDocumento, response.CategoriaIvaId));
    }

    [Fact]
    public async Task CrearAsync_persiste_y_devuelve_el_cliente()
    {
        var repositorio = new ClienteRepositoryFake();
        var servicio = new ClienteService(repositorio, new TenantContextFake { EmpresaId = 1 }, new EmpresaClienteRepositoryFake(), new CategoriaIvaRepositoryFake());

        var response = await servicio.CrearAsync(new CrearClienteRequest
        {
            Nombre = "Ana",
            Apellido = "Gomez",
            Email = "ana@correo.com",
            Telefono = "1122334455",
            CategoriaIvaId = ConsumidorFinal,
            NumeroDocumento = "30000001"
        });

        Assert.True(response.Id > 0);
        Assert.Equal("Ana", response.Nombre);
        Assert.Equal("Gomez", response.Apellido);
        Assert.True(response.Activo);
        Assert.Single(repositorio.Clientes);
    }

    [Fact]
    public async Task ObtenerPorIdAsync_de_un_cliente_inexistente_lanza_excepcion()
    {
        var servicio = new ClienteService(new ClienteRepositoryFake(), new TenantContextFake { EmpresaId = 1 }, new EmpresaClienteRepositoryFake(), new CategoriaIvaRepositoryFake());

        await Assert.ThrowsAsync<ClienteNoEncontradoException>(
            () => servicio.ObtenerPorIdAsync(99));
    }

    [Fact]
    public async Task ActualizarAsync_cambia_los_datos()
    {
        var repositorio = new ClienteRepositoryFake();
        var servicio = new ClienteService(repositorio, new TenantContextFake { EmpresaId = 1 }, new EmpresaClienteRepositoryFake(), new CategoriaIvaRepositoryFake());
        var creado = await servicio.CrearAsync(new CrearClienteRequest
        {
            Nombre = "Ana",
            Apellido = "Gomez",
            Email = "ana@correo.com",
            Telefono = "1122334455",
            CategoriaIvaId = ConsumidorFinal,
            NumeroDocumento = "30000002"
        });

        var response = await servicio.ActualizarAsync(creado.Id, new ActualizarClienteRequest
        {
            Nombre = "Ana",
            Apellido = "Perez",
            Email = "ana.perez@correo.com",
            Telefono = "1199887766"
        });

        Assert.Equal("Perez", response.Apellido);
        Assert.Equal("ana.perez@correo.com", response.Email);
    }

    [Fact]
    public async Task EliminarAsync_desactiva_el_cliente()
    {
        var repositorio = new ClienteRepositoryFake();
        var servicio = new ClienteService(repositorio, new TenantContextFake { EmpresaId = 1 }, new EmpresaClienteRepositoryFake(), new CategoriaIvaRepositoryFake());
        var creado = await servicio.CrearAsync(new CrearClienteRequest
        {
            Nombre = "Ana",
            Apellido = "Gomez",
            Email = "ana@correo.com",
            Telefono = "1122334455",
            CategoriaIvaId = ConsumidorFinal,
            NumeroDocumento = "30000003"
        });

        await servicio.EliminarAsync(creado.Id);

        Assert.False(repositorio.Clientes.Single().Activo);
    }

    [Fact]
    public async Task ObtenerTodosAsync_devuelve_los_clientes_creados()
    {
        var servicio = new ClienteService(new ClienteRepositoryFake(), new TenantContextFake { EmpresaId = 1 }, new EmpresaClienteRepositoryFake(), new CategoriaIvaRepositoryFake());
        await servicio.CrearAsync(new CrearClienteRequest { Nombre = "Ana", Apellido = "Gomez", Email = "ana@correo.com", CategoriaIvaId = ConsumidorFinal, NumeroDocumento = "30000004" });
        await servicio.CrearAsync(new CrearClienteRequest { Nombre = "Luis", Apellido = "Diaz", Email = "luis@correo.com", CategoriaIvaId = ConsumidorFinal, NumeroDocumento = "30000005" });

        var response = await servicio.ObtenerTodosAsync();

        Assert.Equal(2, response.Count);
    }

    private sealed class CategoriaIvaRepositoryFake : ICategoriaIvaRepository
    {
        private readonly List<CategoriaIva> _categorias =
        [
            ConId(new CategoriaIva(1, "Responsable Inscripto", "R. Insc", "A", TipoDocumento.Cuit, 1), ResponsableInscripto),
            ConId(new CategoriaIva(5, "Consumidor Final", "C. Final", "B", TipoDocumento.Dni, 1), ConsumidorFinal)
        ];

        private static CategoriaIva ConId(CategoriaIva categoria, int id)
        {
            typeof(CategoriaIva).GetProperty(nameof(CategoriaIva.Id))!.SetValue(categoria, id);
            return categoria;
        }

        public Task<CategoriaIva?> GetByIdAsync(int id) => Task.FromResult(_categorias.FirstOrDefault(c => c.Id == id));
        public Task<List<CategoriaIva>> GetAllAsync() => Task.FromResult(_categorias.ToList());
        public Task AddAsync(CategoriaIva categoria) => throw new NotSupportedException();
        public Task AddRangeAsync(IEnumerable<CategoriaIva> categorias) => throw new NotSupportedException();
        public Task<bool> ExisteCodigoAsync(int codigoArca, int? idExcluido) => throw new NotSupportedException();
        public Task UpdateAsync(CategoriaIva categoria) => throw new NotSupportedException();
        public Task<Pagina<CategoriaIva>> GetPaginaAsync(ListadoRequest filtro) => throw new NotSupportedException();
        public Task<List<CategoriaIva>> GetFiltradosAsync(ListadoRequest filtro, int maximo) => throw new NotSupportedException();
    }

    private sealed class EmpresaClienteRepositoryFake : IEmpresaClienteRepository
    {
        public List<EmpresaCliente> EmpresaClientes { get; } = new();

        public Task AddAsync(EmpresaCliente empresaCliente)
        {
            EmpresaClientes.Add(empresaCliente);
            return Task.CompletedTask;
        }
    }

    private sealed class ClienteRepositoryFake : IClienteRepository
    {
        private int _ultimoId;

        public List<Cliente> Clientes { get; } = new();

        public Task AddAsync(Cliente cliente)
        {
            _ultimoId++;
            typeof(Cliente).GetProperty(nameof(Cliente.Id))!.SetValue(cliente, _ultimoId);
            Clientes.Add(cliente);
            return Task.CompletedTask;
        }

        public Task<Cliente?> GetByIdAsync(int id)
            => Task.FromResult(Clientes.FirstOrDefault(c => c.Id == id));

        public Task<Cliente?> GetByIdConInactivosAsync(int id) => GetByIdAsync(id);

        public Task<Pagina<Cliente>> GetPaginaAsync(ListadoActivableRequest request) => throw new NotSupportedException();

        public Task<List<Cliente>> GetFiltradosAsync(ListadoActivableRequest request, int maximo) => throw new NotSupportedException();
        public Task<ResumenClientesResponse> GetResumenAsync() => throw new NotSupportedException();
        public Task<List<Cliente>> GetAllAsync()
            => Task.FromResult(Clientes.ToList());

        public Task<bool> ExisteDocumentoAsync(string numeroDocumento, int? idExcluido)
            => Task.FromResult(Clientes.Any(c => c.NumeroDocumento == numeroDocumento && c.Id != idExcluido));

        public Task UpdateAsync(Cliente cliente) => Task.CompletedTask;

        public Task DeleteAsync(Cliente cliente) => Task.CompletedTask;
    }
}
