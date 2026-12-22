using Itinera.Application.Common.Paginacion;
using Itinera.Application.Facturacion.Dtos;
using Itinera.Application.Facturacion.Interfaces;
using Itinera.Api.Services.Exportacion;
using Itinera.Api.Services.Facturacion;
using Itinera.Security.Application.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Itinera.Api.Controllers.Facturacion;

[Authorize(Policy = Permisos.FacturacionVer)]
public sealed class FacturasController(
    IFacturaService facturaService,
    GeneradorPdfFactura generadorPdfFactura,
    ExportadorExcel exportadorExcel)
    : PaginadoController<FacturaResponse, ListadoComercialRequest>(facturaService)
{
    private readonly IFacturaService _facturaService = facturaService;
    private readonly GeneradorPdfFactura _generadorPdfFactura = generadorPdfFactura;
    private readonly ExportadorExcel _exportadorExcel = exportadorExcel;

    private static readonly ColumnaExcel<FacturaResponse>[] ColumnasExportacion =
    [
        new("Factura", factura => factura.Numero),
        new("Cliente", factura => factura.ClienteNombre),
        new("Propuesta", factura => $"#{factura.PropuestaId}"),
        new("Emisión", factura => factura.FechaEmision, ExportadorExcel.FormatoFecha),
        new("Vencimiento", factura => factura.FechaVencimiento, ExportadorExcel.FormatoFecha),
        new("Total", factura => factura.ImporteTotal, ExportadorExcel.FormatoMoneda),
        new("Cobrado", factura => factura.ImporteTotal - factura.SaldoPendiente, ExportadorExcel.FormatoMoneda),
        new("Saldo", factura => factura.SaldoPendiente, ExportadorExcel.FormatoMoneda),
        new("Estado", factura => factura.Estado)
    ];

    [HttpGet("exportar")]
    [Produces(ExportadorExcel.TipoContenido)]
    public async Task<IActionResult> Exportar([FromQuery] ListadoComercialRequest filtro)
    {
        var facturas = await _facturaService.ObtenerFiltradosAsync(filtro);
        var contenido = _exportadorExcel.Generar("Facturas", ColumnasExportacion, facturas);

        return File(contenido, ExportadorExcel.TipoContenido, ExportadorExcel.NombreArchivo("facturas"));
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<FacturaResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<FacturaResponse>>> ObtenerTodos()
        => Ok(await _facturaService.ObtenerTodosAsync());

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(FacturaResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<FacturaResponse>> ObtenerPorId(int id)
        => Ok(await _facturaService.ObtenerPorIdAsync(id));

    [HttpGet("{id:int}/pdf")]
    [Produces("application/pdf")]
    public async Task<IActionResult> DescargarPdf(int id)
    {
        var factura = await _facturaService.ObtenerPorIdAsync(id);
        var contenido = _generadorPdfFactura.Generar(factura);

        return File(contenido, "application/pdf", $"{factura.Numero}.pdf");
    }

    [HttpPost]
    [Authorize(Policy = Permisos.FacturacionCrear)]
    [ProducesResponseType(typeof(FacturaResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<FacturaResponse>> Crear(CrearFacturaRequest request)
    {
        var response = await _facturaService.CrearAsync(request);

        return CreatedAtAction(
            nameof(ObtenerPorId),
            new { id = response.Id },
            response);
    }

    /// <summary>La letra que llevaría la factura de la propuesta, para mostrarla antes de emitirla.</summary>
    [HttpGet("letra")]
    [ProducesResponseType(typeof(LetraFacturaResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<LetraFacturaResponse>> ObtenerLetra([FromQuery] int propuestaId)
        => Ok(await _facturaService.ObtenerLetraAsync(propuestaId));

    [HttpPost("{id:int}/pagos")]
    [Authorize(Policy = Permisos.FacturacionRegistrarPago)]
    [ProducesResponseType(typeof(FacturaResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<FacturaResponse>> RegistrarPago(
        int id,
        RegistrarPagoRequest request)
        => Ok(await _facturaService.RegistrarPagoAsync(id, request));

    [HttpPut("{id:int}/pagos/{pagoId:int}")]
    [Authorize(Policy = Permisos.FacturacionModificarPago)]
    [ProducesResponseType(typeof(FacturaResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<FacturaResponse>> ModificarPago(
        int id,
        int pagoId,
        ModificarPagoRequest request)
        => Ok(await _facturaService.ModificarPagoAsync(id, pagoId, request));

    [HttpPost("{id:int}/anular")]
    [Authorize(Policy = Permisos.FacturacionAnular)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Anular(int id)
    {
        await _facturaService.AnularAsync(id);
        return NoContent();
    }
}
