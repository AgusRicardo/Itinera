using Itinera.Application.Common.Paginacion;
using Itinera.Application.LetrasComprobante.Interfaces;
using Itinera.Domain.Facturacion;
using Microsoft.EntityFrameworkCore;

namespace Itinera.Infrastructure.Persistence.Repositories.Dominio;

public sealed class ReglaLetraComprobanteRepository(AppDbContext context)
    : PaginadoRepository<ReglaLetraComprobante, ListadoRequest>, IReglaLetraComprobanteRepository
{
    private readonly AppDbContext _context = context;

    public Task AddAsync(ReglaLetraComprobante regla) => AddRangeAsync([regla]);

    public Task AddRangeAsync(IEnumerable<ReglaLetraComprobante> reglas)
    {
        _context.ReglasLetraComprobante.AddRange(reglas);
        return _context.SaveChangesAsync();
    }

    public Task<ReglaLetraComprobante?> GetByIdAsync(int id)
        => Activas().FirstOrDefaultAsync(regla => regla.Id == id);

    public Task<ReglaLetraComprobante?> BuscarAsync(string emisor, string receptor)
        => Activas().FirstOrDefaultAsync(regla =>
            regla.Emisor.ToLower() == emisor.Trim().ToLower()
            && regla.Receptor.ToLower() == receptor.Trim().ToLower());

    public Task<bool> ExisteAsync(string emisor, string receptor, int? idExcluido)
        => Activas().AnyAsync(regla =>
            regla.Emisor.ToLower() == emisor.ToLower()
            && regla.Receptor.ToLower() == receptor.ToLower()
            && regla.Id != idExcluido);

    public Task UpdateAsync(ReglaLetraComprobante regla)
        => _context.SaveChangesAsync();

    protected override IQueryable<ReglaLetraComprobante> Filtrar(ListadoRequest filtro)
        => filtro.TextoNormalizado is string texto
            ? Activas().Where(regla =>
                AppDbContext.SinTildes(regla.Emisor).Contains(texto)
                || AppDbContext.SinTildes(regla.Receptor).Contains(texto)
                || regla.Letra.ToLower() == texto)
            : Activas();

    protected override IOrderedQueryable<ReglaLetraComprobante> Ordenar(
        IQueryable<ReglaLetraComprobante> consulta,
        ListadoRequest filtro)
    {
        var ordenada = filtro.Orden switch
        {
            "receptor" => consulta.OrdenarPor(regla => regla.Receptor, filtro.Descendente),
            "letra" => consulta.OrdenarPor(regla => regla.Letra, filtro.Descendente),
            "emisor" => consulta.OrdenarPor(regla => regla.Emisor, filtro.Descendente),
            _ => consulta.OrderBy(regla => regla.Id)
        };

        return ordenada.ThenBy(regla => regla.Id);
    }

    private IQueryable<ReglaLetraComprobante> Activas()
        => _context.ReglasLetraComprobante.Where(regla => regla.Activo);
}
