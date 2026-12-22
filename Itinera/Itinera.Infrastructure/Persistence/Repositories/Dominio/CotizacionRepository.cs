using Itinera.Application.Common.Paginacion;
using Itinera.Application.Cotizaciones.Interfaces;
using Itinera.Domain.Facturacion;
using Microsoft.EntityFrameworkCore;

namespace Itinera.Infrastructure.Persistence.Repositories.Dominio;

public sealed class CotizacionRepository(AppDbContext context)
    : PaginadoRepository<Cotizacion, ListadoRequest>, ICotizacionRepository
{
    public Task<Cotizacion?> GetVigenteAsync(DateOnly fecha)
        => context.Cotizaciones
            .Where(cotizacion => cotizacion.Fecha <= fecha)
            .OrderByDescending(cotizacion => cotizacion.Fecha)
            .ThenByDescending(cotizacion => cotizacion.FechaRegistro)
            .ThenByDescending(cotizacion => cotizacion.Id)
            .FirstOrDefaultAsync();

    public Task AddAsync(Cotizacion cotizacion)
    {
        context.Cotizaciones.Add(cotizacion);
        return context.SaveChangesAsync();
    }

    public Task UpdateAsync(Cotizacion cotizacion) => context.SaveChangesAsync();

    protected override IQueryable<Cotizacion> Filtrar(ListadoRequest filtro) => context.Cotizaciones;

    protected override IOrderedQueryable<Cotizacion> Ordenar(IQueryable<Cotizacion> consulta, ListadoRequest filtro)
    {
        var ordenada = filtro.Orden switch
        {
            "fecha" => consulta.OrdenarPor(cotizacion => cotizacion.Fecha, filtro.Descendente),
            "valor" => consulta.OrdenarPor(cotizacion => cotizacion.Valor, filtro.Descendente),
            "registro" => consulta.OrdenarPor(cotizacion => cotizacion.FechaRegistro, filtro.Descendente),
            "registradoPor" => consulta.OrdenarPor(cotizacion => cotizacion.RegistradoPor, filtro.Descendente),
            _ => consulta.OrderByDescending(cotizacion => cotizacion.Fecha)
        };

        return ordenada.ThenByDescending(cotizacion => cotizacion.FechaRegistro).ThenByDescending(cotizacion => cotizacion.Id);
    }
}
