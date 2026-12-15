using System.Security.Claims;
using CafeteriaQr.Api.Data;
using CafeteriaQr.Api.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using CafeteriaQr.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CafeteriaQr.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/pedidos")]
public class PedidosController(PedidosService pedidosService, CafeteriaDbContext context) : ControllerBase
{
    private int ClienteId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    private IQueryable<PedidoRespuestaDto> Consultar(int? id = null)
    {
        var cliente = ClienteId;
        return context.Pedidos.AsNoTracking()
            .Where(p => p.IdCliente == cliente && (id == null || p.IdPedido == id))
            .OrderByDescending(p => p.Fecha).ThenByDescending(p => p.IdPedido)
            .Select(p => new PedidoRespuestaDto(p.IdPedido, p.Fecha, p.Estado, p.Total,
                p.IdMesaNavigation == null ? null : p.IdMesaNavigation.Numero,
                p.DetallePedido.OrderBy(d => d.IdDetalle).Select(d => new LineaPedidoRespuestaDto(
                    d.IdProductoNavigation.Nombre, d.Cantidad, d.PrecioUnitario,
                    d.Cantidad * d.PrecioUnitario)).ToList()));
    }

    [HttpGet]
    public async Task<IActionResult> Historial() => Ok(await Consultar().ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Detalle(int id)
    {
        var pedido = await Consultar(id).SingleOrDefaultAsync();
        return pedido is null ? NotFound() : Ok(pedido);
    }

    [HttpPost]
    public async Task<ActionResult<PedidoRespuestaDto>> Crear(CrearPedidoDto solicitud)
    {
        try
        {
            var pedido = await pedidosService.CrearAsync(ClienteId, solicitud);
            return pedido is null
                ? NotFound(new { mensaje = "No se encontró el cliente del pedido." })
                : CreatedAtAction(nameof(Detalle), new { id = pedido.Id }, pedido);
        }
        catch (InvalidOperationException error)
        {
            return BadRequest(new { mensaje = error.Message });
        }
    }
}
