using Itinera.Application.Common.Interfaces;
using Itinera.Application.Common.Paginacion;
using Itinera.Domain.Facturacion;

namespace Itinera.Application.CategoriasIva.Interfaces;

public interface ICategoriaIvaRepository : IPaginadoRepository<CategoriaIva, ListadoRequest>
{
    Task AddAsync(CategoriaIva categoria);
    Task AddRangeAsync(IEnumerable<CategoriaIva> categorias);
    Task<CategoriaIva?> GetByIdAsync(int id);
    Task<List<CategoriaIva>> GetAllAsync();
    Task<bool> ExisteCodigoAsync(int codigoArca, int? idExcluido);
    Task UpdateAsync(CategoriaIva categoria);
}
