using Itinera.Application.MediosPago.Dtos;
using Itinera.Application.MediosPago.Interfaces;
using Itinera.Security.Application.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Itinera.Api.Controllers.MediosPago;

[Authorize(Policy = Permisos.FacturacionVer)]
public class MediosPagoController(IMedioPagoService medioPagoService) : ApiController
{
    [HttpGet]
    [ProducesResponseType(typeof(List<MedioPagoResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<MedioPagoResponse>>> ObtenerTodos()
        => Ok(await medioPagoService.ObtenerTodosAsync());
}
