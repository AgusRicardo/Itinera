using Itinera.Application.Common.Paginacion;
using Itinera.Application.PuntosVenta.Interfaces;
using Itinera.Domain.Facturacion;
using Microsoft.EntityFrameworkCore;

namespace Itinera.Infrastructure.Persistence.Repositories.Dominio;

public sealed class PuntoVentaRepository(AppDbContext context)
    : PaginadoRepository<PuntoVenta, ListadoRequest>, IPuntoVentaRepository
{
    private readonly AppDbContext _context = context;

    public Task AddAsync(PuntoVenta puntoVenta)
    {
        _context.PuntosVenta.Add(puntoVenta);
        return _context.SaveChangesAsync();
    }

    public Task<PuntoVenta?> GetByIdAsync(int id)
        => Activos().FirstOrDefaultAsync(puntoVenta => puntoVenta.Id == id);

    public Task<List<PuntoVenta>> GetAllAsync()
        => Activos().OrderBy(puntoVenta => puntoVenta.Numero).ToListAsync();

    public Task<bool> ExisteNumeroAsync(int numero, int? idExcluido)
        => Activos().AnyAsync(puntoVenta => puntoVenta.Numero == numero && puntoVenta.Id != idExcluido);

    public Task UpdateAsync(PuntoVenta puntoVenta)
        => _context.SaveChangesAsync();

    protected override IQueryable<PuntoVenta> Filtrar(ListadoRequest filtro)
        => filtro.TextoNormalizado is string texto
            ? Activos().Where(puntoVenta =>
                puntoVenta.Numero.ToString().Contains(texto)
                || AppDbContext.SinTildes(puntoVenta.Sistema).Contains(texto)
                || AppDbContext.SinTildes(puntoVenta.Domicilio).Contains(texto)
                || AppDbContext.SinTildes(puntoVenta.NombreFantasia ?? string.Empty).Contains(texto)
                || AppDbContext.SinTildes(puntoVenta.Actividad).Contains(texto))
            : Activos();

    protected override IOrderedQueryable<PuntoVenta> Ordenar(IQueryable<PuntoVenta> consulta, ListadoRequest filtro)
    {
        var ordenada = filtro.Orden switch
        {
            "sistema" => consulta.OrdenarPor(puntoVenta => puntoVenta.Sistema, filtro.Descendente),
            "domicilio" => consulta.OrdenarPor(puntoVenta => puntoVenta.Domicilio, filtro.Descendente),
            "nombreFantasia" => consulta.OrdenarPor(puntoVenta => puntoVenta.NombreFantasia, filtro.Descendente),
            "actividad" => consulta.OrdenarPor(puntoVenta => puntoVenta.Actividad, filtro.Descendente),
            _ => consulta.OrdenarPor(puntoVenta => puntoVenta.Numero, filtro.Descendente)
        };

        return ordenada.ThenBy(puntoVenta => puntoVenta.Id);
    }

    private IQueryable<PuntoVenta> Activos()
        => _context.PuntosVenta.Where(puntoVenta => puntoVenta.Activo);
}
