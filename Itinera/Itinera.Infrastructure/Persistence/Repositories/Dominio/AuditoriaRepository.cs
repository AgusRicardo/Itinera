using Itinera.Application.Auditoria;
using Itinera.Application.Auditoria.Dtos;
using Itinera.Application.Auditoria.Interfaces;
using Itinera.Application.Common.Interfaces;
using Itinera.Domain.Common;
using Itinera.Domain.Facturacion;
using Itinera.Domain.Propuestas;
using Itinera.Domain.Usuarios;
using Itinera.Domain.Catalogos;
using Microsoft.EntityFrameworkCore;

namespace Itinera.Infrastructure.Persistence.Repositories.Dominio;

public sealed class AuditoriaRepository(AppDbContext context, ITenantContext tenantContext)
    : PaginadoRepository<RegistroAuditoria, ListarAuditoriaRequest>, IAuditoriaRepository
{
    protected override IQueryable<RegistroAuditoria> Filtrar(ListarAuditoriaRequest filtro)
    {
        var consulta = DeLaEmpresa();

        if (filtro.Tipos.Count > 0)
        {
            var acciones = CatalogoAuditoria.AccionesDe(filtro.Tipos);
            consulta = consulta.Where(registro => acciones.Contains(registro.Accion));
        }

        if (filtro.UsuarioId is Guid usuarioId)
            consulta = consulta.Where(registro => registro.UsuarioId == usuarioId);

        if (!string.IsNullOrWhiteSpace(filtro.Entidad))
            consulta = consulta.Where(registro => registro.Entidad == filtro.Entidad);

        if (!string.IsNullOrWhiteSpace(filtro.EntidadId))
            consulta = consulta.Where(registro => registro.EntidadId == filtro.EntidadId);

        if (filtro.Desde?.UtcDateTime is DateTime desde)
            consulta = consulta.Where(registro => registro.Fecha >= desde);

        if (filtro.Hasta?.UtcDateTime is DateTime hasta)
            consulta = consulta.Where(registro => registro.Fecha < hasta);

        if (filtro.TextoNormalizado is string texto)
            consulta = consulta.Where(registro =>
                AppDbContext.SinTildes(registro.Detalle).Contains(texto)
                || context.Usuarios.Any(usuario => usuario.Id == registro.UsuarioId
                    && AppDbContext.SinTildes(usuario.Nombre).Contains(texto))
                || (registro.Entidad == nameof(Factura) && context.Facturas.Any(factura =>
                    factura.Id.ToString() == registro.EntidadId
                    && AppDbContext.SinTildes(factura.Numero).Contains(texto))));

        return consulta;
    }

    protected override IOrderedQueryable<RegistroAuditoria> Ordenar(
        IQueryable<RegistroAuditoria> consulta,
        ListarAuditoriaRequest filtro)
    {
        var ordenada = filtro.Orden switch
        {
            "fecha" => consulta.OrdenarPor(registro => registro.Fecha, filtro.Descendente),
            "usuario" => consulta.OrdenarPor(
                registro => context.Usuarios
                    .Where(usuario => usuario.Id == registro.UsuarioId)
                    .Select(usuario => usuario.Nombre)
                    .FirstOrDefault(),
                filtro.Descendente),
            _ => consulta.OrderByDescending(registro => registro.Fecha)
        };

        return ordenada.ThenByDescending(registro => registro.Id);
    }

    public Task<List<UsuarioAuditoriaResponse>> GetUsuariosAsync()
        => context.Usuarios
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Where(usuario => context.UsuariosEmpleados.Any(vinculo =>
                vinculo.UsuarioId == usuario.Id && vinculo.Empleado.EmpresaId == tenantContext.EmpresaId))
            .OrderBy(usuario => usuario.Nombre)
            .Select(usuario => new UsuarioAuditoriaResponse(usuario.Id, usuario.Nombre))
            .ToListAsync();

    public Task<Dictionary<Guid, string>> GetNombresDeUsuariosAsync(IReadOnlyCollection<Guid> ids)
        => context.Usuarios
            .AsNoTracking()
            .Where(usuario => ids.Contains(usuario.Id))
            .ToDictionaryAsync(usuario => usuario.Id, usuario => usuario.Nombre);

    public async Task<Dictionary<(string Entidad, string Id), string>> GetNombresDeElementosAsync(
        IReadOnlyCollection<RegistroAuditoria> registros)
    {
        var nombres = new Dictionary<(string, string), string>();

        await AgregarAsync(nameof(Factura), ids => SinFiltros(context.Facturas)
            .Where(factura => ids.Contains(factura.Id)).Select(factura => new Nombre(factura.Id, factura.Numero)));
        await AgregarAsync(nameof(Cliente), ids => SinFiltros(context.Clientes)
            .Where(cliente => ids.Contains(cliente.Id)).Select(cliente => new Nombre(cliente.Id, cliente.Nombre + " " + cliente.Apellido)));
        await AgregarAsync(nameof(Empleado), ids => SinFiltros(context.Empleados)
            .Where(empleado => ids.Contains(empleado.Id)).Select(empleado => new Nombre(empleado.Id, empleado.Nombre + " " + empleado.Apellido)));
        await AgregarAsync(nameof(ConceptoFactura), ids => SinFiltros(context.ConceptosFactura)
            .Where(concepto => ids.Contains(concepto.Id)).Select(concepto => new Nombre(concepto.Id, concepto.Descripcion)));
        await AgregarAsync(nameof(Etiqueta), ids => SinFiltros(context.Etiquetas)
            .Where(etiqueta => ids.Contains(etiqueta.Id)).Select(etiqueta => new Nombre(etiqueta.Id, etiqueta.Nombre)));
        await AgregarAsync(nameof(Actividad), ids => SinFiltros(context.Actividades)
            .Where(actividad => ids.Contains(actividad.Id)).Select(actividad => new Nombre(actividad.Id, actividad.Nombre)));
        await AgregarAsync(nameof(Pais), ids => SinFiltros(context.Paises)
            .Where(pais => ids.Contains(pais.Id)).Select(pais => new Nombre(pais.Id, pais.Nombre)));
        await AgregarAsync(nameof(Ciudad), ids => SinFiltros(context.Ciudades)
            .Where(ciudad => ids.Contains(ciudad.Id)).Select(ciudad => new Nombre(ciudad.Id, ciudad.Nombre)));
        await AgregarAsync(nameof(Destino), ids => SinFiltros(context.Destinos)
            .Where(destino => ids.Contains(destino.Id)).Select(destino => new Nombre(destino.Id, destino.Ciudad.Nombre)));

        var cotizaciones = IdsDe(nameof(Cotizacion));
        foreach (var cotizacion in await SinFiltros(context.Cotizaciones)
            .Where(cotizacion => cotizaciones.Contains(cotizacion.Id)).ToListAsync())
            nombres[(nameof(Cotizacion), cotizacion.Id.ToString())] = $"del {cotizacion.Fecha:dd/MM/yyyy}";

        return nombres;

        List<int> IdsDe(string entidad)
            => registros
                .Where(registro => registro.Entidad == entidad)
                .Select(registro => int.TryParse(registro.EntidadId, out var id) ? id : 0)
                .Where(id => id > 0)
                .Distinct()
                .ToList();

        async Task AgregarAsync(string entidad, Func<List<int>, IQueryable<Nombre>> buscar)
        {
            var ids = IdsDe(entidad);
            if (ids.Count == 0)
                return;

            foreach (var nombre in await buscar(ids).ToListAsync())
                nombres[(entidad, nombre.Id.ToString())] = nombre.Texto;
        }
    }

    /// <summary>
    /// Un intento fallido de ingreso se guarda sin empresa, porque el usuario todavía no entró;
    /// se reconoce por el usuario. Sin empresa en la sesión no se devuelve nada.
    /// </summary>
    private IQueryable<RegistroAuditoria> DeLaEmpresa()
        => SinFiltros(context.RegistrosAuditoria)
            .Where(registro => tenantContext.EmpresaId != null
                && (registro.EmpresaId == tenantContext.EmpresaId
                    || (registro.EmpresaId == null && context.UsuariosEmpleados.Any(vinculo =>
                        vinculo.UsuarioId == registro.UsuarioId
                        && vinculo.Empleado.EmpresaId == tenantContext.EmpresaId))));

    /// <summary>La historia incluye elementos dados de baja, que los filtros globales ocultan.</summary>
    private static IQueryable<T> SinFiltros<T>(IQueryable<T> consulta) where T : class
        => consulta.AsNoTracking().IgnoreQueryFilters();

    private sealed record Nombre(int Id, string Texto);
}
