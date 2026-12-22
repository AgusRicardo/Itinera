using Itinera.Application.Common.Interfaces;
using Itinera.Application.Common.Paginacion;
using Itinera.Domain.Facturacion;

namespace Itinera.Application.LetrasComprobante.Interfaces;

public interface IReglaLetraComprobanteRepository : IPaginadoRepository<ReglaLetraComprobante, ListadoRequest>
{
    Task AddAsync(ReglaLetraComprobante regla);
    Task AddRangeAsync(IEnumerable<ReglaLetraComprobante> reglas);
    Task<ReglaLetraComprobante?> GetByIdAsync(int id);
    Task<ReglaLetraComprobante?> BuscarAsync(string emisor, string receptor);
    Task<bool> ExisteAsync(string emisor, string receptor, int? idExcluido);
    Task UpdateAsync(ReglaLetraComprobante regla);
}
