using CafeteriaQr.Api.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace CafeteriaQr.Api.Controllers;

[ApiController]
[ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
[Route("api/sistema")]
public class SistemaController(CafeteriaDbContext context, ILogger<SistemaController> logger) : ControllerBase
{
    [HttpGet("estado")]
    public async Task<IActionResult> ObtenerEstado(CancellationToken cancellationToken)
    {
        try
        {
            var baseActual = await context.Database.SqlQueryRaw<string>("SELECT DB_NAME() AS [Value]")
                .SingleAsync(cancellationToken);
            return Ok(new { mensaje = "SQL Server disponible.", baseDatos = baseActual });
        }
        catch (SqlException error)
        {
            logger.LogError(error, "No se pudo consultar el estado de la base de CafeQR.");
            return StatusCode(503, new { mensaje = "No se pudo conectar con SQL Server." });
        }
    }
}

