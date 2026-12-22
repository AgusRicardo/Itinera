using Itinera.Application.Common.Interfaces;
using Itinera.Application.Common.Paginacion;
using Itinera.Application.Common.Services;
using Itinera.Application.Cotizaciones.Dtos;
using Itinera.Application.Cotizaciones.Interfaces;
using Itinera.Domain.Common;
using Itinera.Domain.Facturacion;

namespace Itinera.Application.Cotizaciones.Services;

public sealed class CotizacionService(
    ICotizacionRepository cotizacionRepository,
    ITenantContext tenantContext,
    ICurrentUserService currentUserService)
    : PaginadoService<Cotizacion, CotizacionResponse, ListadoRequest>(cotizacionRepository), ICotizacionService
{
    private readonly ICotizacionRepository _cotizacionRepository = cotizacionRepository;

    public async Task<CotizacionResponse?> ObtenerVigenteAsync(DateOnly? fecha)
    {
        var vigente = await _cotizacionRepository.GetVigenteAsync(
            fecha ?? DateOnly.FromDateTime(FechaComercial.Hoy()));

        return vigente is null ? null : ToResponse(vigente);
    }

    public async Task<CotizacionResponse> RegistrarAsync(RegistrarCotizacionRequest request)
    {
        var empresaId = tenantContext.EmpresaId
            ?? throw new InvalidOperationException("No se pudo determinar la empresa del usuario.");
        // Cada carga queda registrada: si ya había una ese día, la nueva pasa a ser la vigente.
        var cotizacion = new Cotizacion(empresaId, request.Fecha, request.Valor, currentUserService.Nombre);
        await _cotizacionRepository.AddAsync(cotizacion);

        return ToResponse(cotizacion);
    }

    protected override List<CotizacionResponse> Convertir(IEnumerable<Cotizacion> entidades)
        => entidades.Select(ToResponse).ToList();

    private static CotizacionResponse ToResponse(Cotizacion cotizacion)
        => new(cotizacion.Id, cotizacion.Fecha, cotizacion.Valor, cotizacion.FechaRegistro, cotizacion.RegistradoPor);
}
