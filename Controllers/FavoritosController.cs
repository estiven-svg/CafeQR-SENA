using System.Security.Claims;
using CafeteriaQr.Api.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CafeteriaQr.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/favoritos")]
public class FavoritosController(CafeteriaDbContext context) : ControllerBase
{
    private int ClienteId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> Listar() => Ok(await context.Database.SqlQuery<int>(
        $"SELECT id_producto AS [Value] FROM dbo.favoritos WHERE id_cliente = {ClienteId}").ToListAsync());

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Agregar(int id)
    {
        if (!await context.Productos.AnyAsync(p => p.IdProducto == id && p.Activo)) return NotFound();
        await context.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT dbo.favoritos (id_cliente, id_producto)
            SELECT {ClienteId}, {id}
            WHERE NOT EXISTS (
                SELECT 1 FROM dbo.favoritos WITH (UPDLOCK, HOLDLOCK)
                WHERE id_cliente = {ClienteId} AND id_producto = {id}
            )
            """);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Quitar(int id)
    {
        await context.Database.ExecuteSqlInterpolatedAsync(
            $"DELETE FROM dbo.favoritos WHERE id_cliente = {ClienteId} AND id_producto = {id}");
        return NoContent();
    }
}

