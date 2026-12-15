using System.Security.Claims;
using CafeteriaQr.Api.Data;
using CafeteriaQr.Api.DTOs;
using CafeteriaQr.Api.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace CafeteriaQr.Api.Services;

public class ClientesService(CafeteriaDbContext context)
{
    private readonly PasswordHasher<Clientes> hasher = new();

    public async Task<ClienteDto?> RegistrarAsync(CrearClienteDto solicitud)
    {
        var cliente = new Clientes
        {
            Nombre = solicitud.Nombre.Trim(),
            Correo = solicitud.Correo.Trim().ToLowerInvariant(),
            Telefono = string.IsNullOrWhiteSpace(solicitud.Telefono) ? null : solicitud.Telefono.Trim()
        };
        cliente.PasswordHash = hasher.HashPassword(cliente, solicitud.Contrasena);
        context.Clientes.Add(cliente);
        try
        {
            await context.SaveChangesAsync();
            return Datos(cliente);
        }
        catch (DbUpdateException error) when (error.InnerException is SqlException { Number: 2601 or 2627 })
        {
            return null;
        }
    }

    public async Task<ClienteDto?> ValidarAsync(IniciarSesionDto solicitud)
    {
        var correo = solicitud.Correo.Trim().ToLowerInvariant();
        var cliente = await context.Clientes.AsNoTracking().SingleOrDefaultAsync(c => c.Correo == correo);
        if (string.IsNullOrEmpty(cliente?.PasswordHash)) return null;
        try
        {
            return hasher.VerifyHashedPassword(cliente, cliente.PasswordHash, solicitud.Contrasena)
                == PasswordVerificationResult.Failed ? null : Datos(cliente);
        }
        catch (FormatException)
        {
            return null;
        }
    }

    public Task<ClienteDto?> ObtenerAsync(int id) => context.Clientes.AsNoTracking()
        .Where(c => c.IdCliente == id)
        .Select(c => new ClienteDto(c.IdCliente, c.Nombre, c.Correo, c.Telefono))
        .SingleOrDefaultAsync();

    public static int? Identificador(ClaimsPrincipal usuario) =>
        int.TryParse(usuario.FindFirstValue(ClaimTypes.NameIdentifier), out var id) && id > 0 ? id : null;

    public static Task AutenticarAsync(HttpContext contexto, ClienteDto cliente) =>
        contexto.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(new ClaimsIdentity(
                [new Claim(ClaimTypes.NameIdentifier, cliente.Id.ToString())],
                CookieAuthenticationDefaults.AuthenticationScheme)));

    private static ClienteDto Datos(Clientes cliente) =>
        new(cliente.IdCliente, cliente.Nombre, cliente.Correo, cliente.Telefono);
}

