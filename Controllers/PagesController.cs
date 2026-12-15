using CafeteriaQr.Api.DTOs;
using CafeteriaQr.Api.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CafeQr.Web.Controllers;

[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[Route("Pages")]
public class PagesController(ClientesService clientes) : Controller
{
    private static readonly Dictionary<string, string> Pantallas = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Bienvenida"] = "Bienvenida",
        ["Carrito"] = "Carrito",
        ["Categorias"] = "Categorias",
        ["Confirmacion"] = "Confirmacion",
        ["InicioSesion"] = "InicioSesion",
        ["Inicio"] = "Inicio",
        ["Menu"] = "Menu",
        ["MiPedido"] = "MiPedido",
        ["Perfil"] = "Perfil",
        ["Registro"] = "Registro"
    };

    [HttpGet("")]
    public IActionResult Index() => View("Bienvenida");

    [HttpGet("{screen}")]
    public async Task<IActionResult> Ver(string screen)
    {
        if (!Pantallas.TryGetValue(screen, out var vista)) return NotFound();
        if (vista == "Confirmacion" && User.Identity?.IsAuthenticated != true)
            return RedirectToAction(nameof(Ver), new { screen = "InicioSesion" });

        if ((vista is "Inicio" or "Perfil") && ClientesService.Identificador(User) is int id)
        {
            var cliente = await clientes.ObtenerAsync(id);
            if (cliente is null) await HttpContext.SignOutAsync();
            ViewData["Cliente"] = cliente;
        }

        return vista switch
        {
            "Menu" => RedirectToAction(nameof(Ver), new { screen = "Categorias" }),
            "MiPedido" => RedirectToAction(nameof(Ver), new { screen = "Carrito" }),
            _ => View(vista)
        };
    }

    [HttpPost("InicioSesion")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Entrar(IniciarSesionDto solicitud)
    {
        if (!ModelState.IsValid) return ErrorFormulario("InicioSesion", "Revisa el correo y la contraseña.");
        var cliente = await clientes.ValidarAsync(solicitud);
        if (cliente is null) return ErrorFormulario("InicioSesion", "Correo o contraseña incorrectos.");
        await ClientesService.AutenticarAsync(HttpContext, cliente);
        return RedirectToAction(nameof(Ver), new { screen = "Inicio", sesion = "iniciada" });
    }

    [HttpPost("Registro")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Registrar(CrearClienteDto solicitud, string? confirmarClave)
    {
        if (!ModelState.IsValid) return ErrorFormulario("Registro", "Revisa tus datos y usa una contraseña de al menos 8 caracteres.");
        if (solicitud.Contrasena != confirmarClave) return ErrorFormulario("Registro", "Las contraseñas no coinciden.");
        var cliente = await clientes.RegistrarAsync(solicitud);
        if (cliente is null) return ErrorFormulario("Registro", "Ya existe una cuenta registrada con ese correo.");
        await ClientesService.AutenticarAsync(HttpContext, cliente);
        return RedirectToAction(nameof(Ver), new { screen = "Inicio", sesion = "iniciada" });
    }

    [Authorize]
    [HttpPost("CerrarSesion")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Salir()
    {
        await HttpContext.SignOutAsync();
        return RedirectToAction(nameof(Ver), new { screen = "InicioSesion" });
    }

    private IActionResult ErrorFormulario(string vista, string mensaje)
    {
        ViewData["ErrorFormulario"] = mensaje;
        return View(vista);
    }

}
