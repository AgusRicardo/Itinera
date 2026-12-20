using Itinera.Application.Auditoria;
using Itinera.Application.Auditoria.Dtos;
using Itinera.Application.Auditoria.Services;
using Itinera.Domain.Common;
using Itinera.Domain.Propuestas;
using Itinera.Infrastructure.Persistence;
using Itinera.Infrastructure.Persistence.Repositories.Dominio;
using Itinera.UnitTests.Common;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Itinera.UnitTests.Integration;

[Collection("PostgreSQL")]
[Trait("Category", "Integration")]
public sealed class AuditoriaTests(PostgresFixture fixture)
{
    [Fact]
    public async Task La_consulta_solo_devuelve_registros_de_la_empresa()
    {
        var propia = Random.Shared.Next(1_000_000, int.MaxValue);
        await using var contexto = fixture.CrearContexto();
        contexto.RegistrosAuditoria.AddRange(
            Registro(propia, AccionAuditoria.AnularFactura),
            Registro(propia, AccionAuditoria.IniciarSesion),
            Registro(propia - 1, AccionAuditoria.AnularFactura),
            Registro(null, AccionAuditoria.AnularFactura));
        await contexto.SaveChangesAsync();

        var todos = await ObtenerAsync(contexto, propia, new ListarAuditoriaRequest());
        var facturacion = await ObtenerAsync(
            contexto, propia, new ListarAuditoriaRequest { Tipos = [TipoAuditoria.Facturacion] });
        var sinEmpresa = await ObtenerAsync(contexto, null, new ListarAuditoriaRequest());

        Assert.Equal(2, todos.Count);
        Assert.Equal("Factura anulada", Assert.Single(facturacion).Accion);
        Assert.Empty(sinEmpresa);
    }

    [Fact]
    public async Task El_alta_guarda_los_datos_y_la_modificacion_el_valor_anterior()
    {
        var nombre = $"País {Guid.NewGuid():N}";
        await using var contexto = fixture.CrearContexto();
        var pais = new Pais(nombre);
        contexto.Paises.Add(pais);
        await contexto.SaveChangesAsync();
        pais.ActualizarNombre($"{nombre} B");
        await contexto.SaveChangesAsync();

        var detalles = await contexto.RegistrosAuditoria
            .Where(registro => registro.Entidad == nameof(Pais) && registro.EntidadId == pais.Id.ToString())
            .OrderBy(registro => registro.Id)
            .Select(registro => registro.Detalle)
            .ToListAsync();

        Assert.Contains($"Nombre: {nombre}", detalles[0]);
        Assert.Equal($"Nombre: {nombre} → {nombre} B", detalles[1]);
        Assert.Null(contexto.Database.CurrentTransaction);
    }

    [Fact]
    public async Task Si_falla_la_operacion_no_se_guarda_ni_el_cambio_ni_su_registro()
    {
        var nombre = $"País {Guid.NewGuid():N}";
        await using (var contexto = fixture.CrearContexto())
        {
            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                new UnidadDeTrabajo(contexto).EjecutarAsync<int>(async () =>
                {
                    contexto.Paises.Add(new Pais(nombre));
                    await contexto.SaveChangesAsync();
                    throw new InvalidOperationException();
                }));
        }

        await using var verificacion = fixture.CrearContexto();
        Assert.False(await verificacion.Paises.AnyAsync(pais => pais.Nombre == nombre));
        Assert.False(await verificacion.RegistrosAuditoria.AnyAsync(registro => registro.Detalle.Contains(nombre)));
    }

    private static Task<List<RegistroAuditoriaResponse>> ObtenerAsync(
        AppDbContext contexto,
        int? empresaId,
        ListarAuditoriaRequest filtro)
        => new ConsultaAuditoriaService(
                new AuditoriaRepository(contexto, new TenantContextFake { EmpresaId = empresaId }))
            .ObtenerFiltradosAsync(filtro);

    private static RegistroAuditoria Registro(int? empresaId, AccionAuditoria accion)
        => new(Guid.NewGuid(), empresaId, accion, "Factura", "999999999", string.Empty);
}
