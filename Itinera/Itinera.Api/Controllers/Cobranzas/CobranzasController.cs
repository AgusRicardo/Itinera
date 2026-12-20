using Itinera.Api.Services.Exportacion;
using Itinera.Application.Cobranzas.Dtos;
using Itinera.Application.Cobranzas.Interfaces;
using Itinera.Security.Application.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Itinera.Api.Controllers.Cobranzas;

[Authorize(Policy = Permisos.CobranzasVer)]
public sealed class CobranzasController(
    ICobranzasService cobranzasService,
    ExportadorExcel exportadorExcel) : ApiController
{
    private static readonly ColumnaExcel<DeudorResponse>[] ColumnasExportacion =
    [
        new("Cliente", deudor => deudor.Cliente),
        new("Email", deudor => deudor.Email),
        new("Teléfono", deudor => deudor.Telefono),
        new("Facturas", deudor => deudor.Facturas),
        new("Saldo", deudor => deudor.Saldo, ExportadorExcel.FormatoMoneda),
        new("Vencido", deudor => deudor.Vencido, ExportadorExcel.FormatoMoneda),
        new("Días de atraso", deudor => deudor.DiasDeAtraso),
        new("Último pago", deudor => deudor.UltimoPago, ExportadorExcel.FormatoFecha)
    ];

    [HttpGet]
    [ProducesResponseType(typeof(CobranzasResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<CobranzasResponse>> Obtener([FromQuery] int? empleadoId)
        => Ok(await cobranzasService.ObtenerAsync(empleadoId));

    [HttpGet("exportar")]
    [Produces(ExportadorExcel.TipoContenido)]
    public async Task<IActionResult> Exportar([FromQuery] int? empleadoId)
    {
        var cobranzas = await cobranzasService.ObtenerAsync(empleadoId);
        var contenido = exportadorExcel.Generar("Cobranzas", ColumnasExportacion, cobranzas.Clientes);

        return File(contenido, ExportadorExcel.TipoContenido, ExportadorExcel.NombreArchivo("cobranzas"));
    }
}
