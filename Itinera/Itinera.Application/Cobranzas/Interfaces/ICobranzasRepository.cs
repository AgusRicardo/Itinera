using Itinera.Application.Cobranzas.Dtos;

namespace Itinera.Application.Cobranzas.Interfaces;

public interface ICobranzasRepository
{
    Task<List<FacturaPendienteDto>> GetPendientesAsync(int? empleadoId);
    Task<List<PagoCobradoDto>> GetPagosAsync(int? empleadoId);

    /// <summary>Agentes que tienen facturas, para el filtro.</summary>
    Task<List<AgenteCobranzaResponse>> GetAgentesAsync();
}
