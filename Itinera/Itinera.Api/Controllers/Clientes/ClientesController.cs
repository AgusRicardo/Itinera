using Itinera.Application.Common.Paginacion;
using Itinera.Application.Clientes.Dtos;
using Itinera.Application.Clientes.Interfaces;
using Itinera.Security.Application.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Itinera.Api.Controllers.Clientes;

[Authorize(Policy = Permisos.ClientesVer)]
public class ClientesController(IClienteService clienteService)
    : PaginadoController<ClienteResponse, ListadoActivableRequest>(clienteService)
{
    private readonly IClienteService _clienteService = clienteService;

    [HttpPost]
    [Authorize(Policy = Permisos.ClientesCrear)]
    [ProducesResponseType(typeof(ClienteResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ClienteResponse>> Crear(CrearClienteRequest request)
    {
        var response = await _clienteService.CrearAsync(request);

        return CreatedAtAction(
            nameof(ObtenerPorId),
            new { id = response.Id },
            response);
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<ClienteResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ClienteResponse>>> ObtenerTodos()
    {
        var response = await _clienteService.ObtenerTodosAsync();

        return Ok(response);
    }

    [HttpGet("resumen")]
    [ProducesResponseType(typeof(ResumenClientesResponse), StatusCodes.Status200OK)]
    public async Task<ActionResult<ResumenClientesResponse>> ObtenerResumen()
        => Ok(await _clienteService.ObtenerResumenAsync());

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ClienteResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ClienteResponse>> ObtenerPorId(int id)
    {
        var response = await _clienteService.ObtenerPorIdAsync(id);

        return Ok(response);
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = Permisos.ClientesModificar)]
    [ProducesResponseType(typeof(ClienteResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ClienteResponse>> Actualizar(int id, ActualizarClienteRequest request)
    {
        if (request.Activo is not null && !User.HasClaim(Permisos.ClaimType, Permisos.ClientesCambiarEstado))
            return Forbid();

        var response = await _clienteService.ActualizarAsync(id, request);

        return Ok(response);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = Permisos.ClientesCambiarEstado)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Eliminar(int id)
    {
        await _clienteService.EliminarAsync(id);

        return NoContent();
    }
}
