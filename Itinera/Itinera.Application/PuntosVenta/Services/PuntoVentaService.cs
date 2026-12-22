using Itinera.Application.Common.Exceptions;
using Itinera.Application.Common.Interfaces;
using Itinera.Application.Common.Paginacion;
using Itinera.Application.Common.Services;
using Itinera.Application.PuntosVenta.Dtos;
using Itinera.Application.PuntosVenta.Interfaces;
using Itinera.Application.PuntosVenta.Mappers;
using Itinera.Domain.Facturacion;

namespace Itinera.Application.PuntosVenta.Services;

public sealed class PuntoVentaService(
    IPuntoVentaRepository puntoVentaRepository,
    ITenantContext tenantContext)
    : PaginadoService<PuntoVenta, PuntoVentaResponse, ListadoRequest>(puntoVentaRepository),
        IPuntoVentaService
{
    private readonly IPuntoVentaRepository _puntoVentaRepository = puntoVentaRepository;

    public async Task<List<PuntoVentaResponse>> ObtenerTodosAsync()
        => PuntoVentaMapper.ToResponse(await _puntoVentaRepository.GetAllAsync());

    public async Task<PuntoVentaResponse> ObtenerPorIdAsync(int id)
        => PuntoVentaMapper.ToResponse(await ObtenerPuntoVentaById(id));

    public async Task<PuntoVentaResponse> CrearAsync(PuntoVentaRequest request)
    {
        var empresaId = tenantContext.EmpresaId
            ?? throw new InvalidOperationException("No se pudo determinar la empresa del usuario.");
        await ValidarNumeroAsync(request.Numero, null);

        var puntoVenta = new PuntoVenta(
            request.Numero, request.Sistema, request.Domicilio, request.NombreFantasia, request.Actividad, empresaId);
        await _puntoVentaRepository.AddAsync(puntoVenta);

        return PuntoVentaMapper.ToResponse(puntoVenta);
    }

    public async Task<PuntoVentaResponse> ActualizarAsync(int id, PuntoVentaRequest request)
    {
        var puntoVenta = await ObtenerPuntoVentaById(id);
        await ValidarNumeroAsync(request.Numero, id);

        puntoVenta.Actualizar(request.Numero, request.Sistema, request.Domicilio, request.NombreFantasia, request.Actividad);
        await _puntoVentaRepository.UpdateAsync(puntoVenta);

        return PuntoVentaMapper.ToResponse(puntoVenta);
    }

    public async Task EliminarAsync(int id)
    {
        var puntoVenta = await ObtenerPuntoVentaById(id);
        puntoVenta.Desactivar();
        await _puntoVentaRepository.UpdateAsync(puntoVenta);
    }

    protected override List<PuntoVentaResponse> Convertir(IEnumerable<PuntoVenta> entidades)
        => PuntoVentaMapper.ToResponse(entidades);

    private async Task ValidarNumeroAsync(int numero, int? idExcluido)
    {
        if (await _puntoVentaRepository.ExisteNumeroAsync(numero, idExcluido))
            throw new InvalidOperationException($"Ya existe el punto de venta {numero:00000}.");
    }

    private async Task<PuntoVenta> ObtenerPuntoVentaById(int id)
        => await _puntoVentaRepository.GetByIdAsync(id)
            ?? throw new PuntoVentaNoEncontradoException(id);
}
