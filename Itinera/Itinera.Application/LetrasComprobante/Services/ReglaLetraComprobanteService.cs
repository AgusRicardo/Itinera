using Itinera.Application.Common.Exceptions;
using Itinera.Application.Common.Interfaces;
using Itinera.Application.Common.Paginacion;
using Itinera.Application.Common.Services;
using Itinera.Application.LetrasComprobante.Dtos;
using Itinera.Application.LetrasComprobante.Interfaces;
using Itinera.Application.LetrasComprobante.Mappers;
using Itinera.Domain.Facturacion;

namespace Itinera.Application.LetrasComprobante.Services;

public sealed class ReglaLetraComprobanteService(
    IReglaLetraComprobanteRepository reglaRepository,
    ITenantContext tenantContext)
    : PaginadoService<ReglaLetraComprobante, ReglaLetraComprobanteResponse, ListadoRequest>(reglaRepository),
        IReglaLetraComprobanteService
{
    private readonly IReglaLetraComprobanteRepository _reglaRepository = reglaRepository;

    public async Task<ReglaLetraComprobanteResponse> ObtenerPorIdAsync(int id)
        => ReglaLetraComprobanteMapper.ToResponse(await ObtenerReglaById(id));

    public async Task<ReglaLetraComprobanteResponse> CrearAsync(ReglaLetraComprobanteRequest request)
    {
        var empresaId = tenantContext.EmpresaId
            ?? throw new InvalidOperationException("No se pudo determinar la empresa del usuario.");
        await ValidarCombinacionAsync(request, null);

        var regla = new ReglaLetraComprobante(request.Emisor, request.Receptor, request.Letra, empresaId);
        await _reglaRepository.AddAsync(regla);

        return ReglaLetraComprobanteMapper.ToResponse(regla);
    }

    public async Task<ReglaLetraComprobanteResponse> ActualizarAsync(int id, ReglaLetraComprobanteRequest request)
    {
        var regla = await ObtenerReglaById(id);
        await ValidarCombinacionAsync(request, id);

        regla.Actualizar(request.Emisor, request.Receptor, request.Letra);
        await _reglaRepository.UpdateAsync(regla);

        return ReglaLetraComprobanteMapper.ToResponse(regla);
    }

    public async Task EliminarAsync(int id)
    {
        var regla = await ObtenerReglaById(id);
        regla.Desactivar();
        await _reglaRepository.UpdateAsync(regla);
    }

    protected override List<ReglaLetraComprobanteResponse> Convertir(IEnumerable<ReglaLetraComprobante> entidades)
        => ReglaLetraComprobanteMapper.ToResponse(entidades);

    private async Task ValidarCombinacionAsync(ReglaLetraComprobanteRequest request, int? idExcluido)
    {
        if (await _reglaRepository.ExisteAsync(request.Emisor.Trim(), request.Receptor.Trim(), idExcluido))
            throw new InvalidOperationException("Ya hay una letra para ese emisor y ese receptor.");
    }

    private async Task<ReglaLetraComprobante> ObtenerReglaById(int id)
        => await _reglaRepository.GetByIdAsync(id)
            ?? throw new ReglaLetraComprobanteNoEncontradaException(id);
}
