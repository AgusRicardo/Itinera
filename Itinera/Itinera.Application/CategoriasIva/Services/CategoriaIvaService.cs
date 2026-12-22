using Itinera.Application.CategoriasIva.Dtos;
using Itinera.Application.CategoriasIva.Interfaces;
using Itinera.Application.CategoriasIva.Mappers;
using Itinera.Application.Common.Exceptions;
using Itinera.Application.Common.Interfaces;
using Itinera.Application.Common.Paginacion;
using Itinera.Application.Common.Services;
using Itinera.Domain.Facturacion;

namespace Itinera.Application.CategoriasIva.Services;

public sealed class CategoriaIvaService(
    ICategoriaIvaRepository categoriaRepository,
    ITenantContext tenantContext)
    : PaginadoService<CategoriaIva, CategoriaIvaResponse, ListadoRequest>(categoriaRepository),
        ICategoriaIvaService
{
    private readonly ICategoriaIvaRepository _categoriaRepository = categoriaRepository;

    public async Task<List<CategoriaIvaResponse>> ObtenerTodasAsync()
        => CategoriaIvaMapper.ToResponse(await _categoriaRepository.GetAllAsync());

    public async Task<CategoriaIvaResponse> ObtenerPorIdAsync(int id)
        => CategoriaIvaMapper.ToResponse(await ObtenerCategoriaById(id));

    public async Task<CategoriaIvaResponse> CrearAsync(CategoriaIvaRequest request)
    {
        var empresaId = tenantContext.EmpresaId
            ?? throw new InvalidOperationException("No se pudo determinar la empresa del usuario.");
        await ValidarCodigoAsync(request.CodigoArca, null);

        var categoria = new CategoriaIva(
            request.CodigoArca, request.Nombre, request.Abreviatura, request.LetraComprobante, request.TipoDocumento, empresaId);
        await _categoriaRepository.AddAsync(categoria);

        return CategoriaIvaMapper.ToResponse(categoria);
    }

    public async Task<CategoriaIvaResponse> ActualizarAsync(int id, CategoriaIvaRequest request)
    {
        var categoria = await ObtenerCategoriaById(id);
        await ValidarCodigoAsync(request.CodigoArca, id);

        categoria.Actualizar(
            request.CodigoArca, request.Nombre, request.Abreviatura, request.LetraComprobante, request.TipoDocumento);
        await _categoriaRepository.UpdateAsync(categoria);

        return CategoriaIvaMapper.ToResponse(categoria);
    }

    public async Task EliminarAsync(int id)
    {
        var categoria = await ObtenerCategoriaById(id);
        categoria.Desactivar();
        await _categoriaRepository.UpdateAsync(categoria);
    }

    protected override List<CategoriaIvaResponse> Convertir(IEnumerable<CategoriaIva> entidades)
        => CategoriaIvaMapper.ToResponse(entidades);

    private async Task ValidarCodigoAsync(int codigoArca, int? idExcluido)
    {
        if (await _categoriaRepository.ExisteCodigoAsync(codigoArca, idExcluido))
            throw new InvalidOperationException($"Ya existe una categoría con el código de ARCA {codigoArca}.");
    }

    private async Task<CategoriaIva> ObtenerCategoriaById(int id)
        => await _categoriaRepository.GetByIdAsync(id)
            ?? throw new CategoriaIvaNoEncontradaException(id);
}
