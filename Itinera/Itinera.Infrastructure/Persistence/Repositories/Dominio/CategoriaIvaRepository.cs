using Itinera.Application.CategoriasIva.Interfaces;
using Itinera.Application.Common.Paginacion;
using Itinera.Domain.Facturacion;
using Microsoft.EntityFrameworkCore;

namespace Itinera.Infrastructure.Persistence.Repositories.Dominio;

public sealed class CategoriaIvaRepository(AppDbContext context)
    : PaginadoRepository<CategoriaIva, ListadoRequest>, ICategoriaIvaRepository
{
    private readonly AppDbContext _context = context;

    public Task AddAsync(CategoriaIva categoria) => AddRangeAsync([categoria]);

    public Task AddRangeAsync(IEnumerable<CategoriaIva> categorias)
    {
        _context.CategoriasIva.AddRange(categorias);
        return _context.SaveChangesAsync();
    }

    public Task<CategoriaIva?> GetByIdAsync(int id)
        => Activas().FirstOrDefaultAsync(categoria => categoria.Id == id);

    public Task<List<CategoriaIva>> GetAllAsync()
        => Activas().OrderBy(categoria => categoria.CodigoArca).ToListAsync();

    public Task<bool> ExisteCodigoAsync(int codigoArca, int? idExcluido)
        => Activas().AnyAsync(categoria => categoria.CodigoArca == codigoArca && categoria.Id != idExcluido);

    public Task UpdateAsync(CategoriaIva categoria)
        => _context.SaveChangesAsync();

    protected override IQueryable<CategoriaIva> Filtrar(ListadoRequest filtro)
        => filtro.TextoNormalizado is string texto
            ? Activas().Where(categoria =>
                categoria.CodigoArca.ToString() == texto
                || AppDbContext.SinTildes(categoria.Nombre).Contains(texto)
                || AppDbContext.SinTildes(categoria.Abreviatura).Contains(texto))
            : Activas();

    protected override IOrderedQueryable<CategoriaIva> Ordenar(IQueryable<CategoriaIva> consulta, ListadoRequest filtro)
    {
        var ordenada = filtro.Orden switch
        {
            "nombre" => consulta.OrdenarPor(categoria => categoria.Nombre, filtro.Descendente),
            "abreviatura" => consulta.OrdenarPor(categoria => categoria.Abreviatura, filtro.Descendente),
            "letra" => consulta.OrdenarPor(categoria => categoria.LetraComprobante, filtro.Descendente),
            _ => consulta.OrdenarPor(categoria => categoria.CodigoArca, filtro.Descendente)
        };

        return ordenada.ThenBy(categoria => categoria.Id);
    }

    private IQueryable<CategoriaIva> Activas()
        => _context.CategoriasIva.Where(categoria => categoria.Activo);
}
