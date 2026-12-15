using CafeteriaQr.Api.Data;
using CafeteriaQr.Api.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CafeteriaQr.Api.Controllers;

[ApiController]
[Route("api/catalogo")]
public class CatalogoController(CafeteriaDbContext context) : ControllerBase
{
    [HttpGet("categorias")]
    public async Task<ActionResult<IEnumerable<CategoriaDto>>> ObtenerCategorias()
    {
        return Ok(await context.Categorias.AsNoTracking()
            .OrderBy(categoria => categoria.Nombre)
            .Select(categoria => new CategoriaDto(categoria.IdCategoria, categoria.Nombre))
            .ToListAsync());
    }

    [HttpGet("productos")]
    public async Task<ActionResult<IEnumerable<ProductoDto>>> ObtenerProductos([FromQuery] int? categoriaId)
    {
        var consulta = context.Productos.AsNoTracking().Where(producto => producto.Activo);

        if (categoriaId.HasValue)
        {
            consulta = consulta.Where(producto => producto.IdCategoria == categoriaId);
        }

        return Ok(await consulta.OrderBy(producto => producto.Nombre)
            .Select(producto => new ProductoDto(producto.IdProducto, producto.Nombre, producto.Precio, producto.IdCategoria, producto.IdCategoriaNavigation.Nombre, producto.ImagenRuta))
            .ToListAsync());
    }

    [HttpGet("mesas")]
    public async Task<ActionResult<IEnumerable<MesaDto>>> ObtenerMesas()
    {
        return Ok(await context.Mesas.AsNoTracking().OrderBy(mesa => mesa.Numero)
            .Select(mesa => new MesaDto(mesa.IdMesa, mesa.Numero, mesa.Capacidad, mesa.Estado)).ToListAsync());
    }
}
