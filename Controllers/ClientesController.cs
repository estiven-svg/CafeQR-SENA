using CafeteriaQr.Api.DTOs;
using CafeteriaQr.Api.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CafeteriaQr.Api.Controllers;

[ApiController]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[Route("api/clientes")]
public class ClientesController(ClientesService clientes) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<ClienteDto>> Crear(CrearClienteDto solicitud)
    {
        var cliente = await clientes.RegistrarAsync(solicitud);
        if (cliente is null) return Conflict(new { mensaje = "Ya existe una cuenta registrada con ese correo." });
        await ClientesService.AutenticarAsync(HttpContext, cliente);
        return CreatedAtAction(nameof(ObtenerPorId), new { id = cliente.Id }, cliente);
    }

    [HttpPost("iniciar-sesion")]
    public async Task<ActionResult<ClienteDto>> IniciarSesion(IniciarSesionDto solicitud)
    {
        var cliente = await clientes.ValidarAsync(solicitud);
        if (cliente is null) return Unauthorized(new { mensaje = "Correo o contraseña incorrectos." });
        await ClientesService.AutenticarAsync(HttpContext, cliente);
        return Ok(cliente);
    }

    [Authorize]
    [HttpGet("actual")]
    public async Task<ActionResult<ClienteDto>> Actual()
    {
        var id = ClientesService.Identificador(User);
        var cliente = id.HasValue ? await clientes.ObtenerAsync(id.Value) : null;
        if (cliente is not null) return Ok(cliente);
        await HttpContext.SignOutAsync();
        return Unauthorized(new { mensaje = "Tu sesión terminó. Vuelve a iniciar sesión." });
    }

    [Authorize]
    [HttpPost("cerrar-sesion")]
    public async Task<IActionResult> CerrarSesion()
    {
        await HttpContext.SignOutAsync();
        return NoContent();
    }

    [Authorize]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<ClienteDto>> ObtenerPorId(int id)
    {
        if (ClientesService.Identificador(User) != id) return NotFound();
        var cliente = await clientes.ObtenerAsync(id);
        return cliente is null ? NotFound() : Ok(cliente);
    }
}

