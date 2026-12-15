using CafeteriaQr.Api.Data;
using CafeteriaQr.Api.DTOs;
using CafeteriaQr.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace CafeteriaQr.Api.Services;

public class PedidosService(CafeteriaDbContext context)
{
    public async Task<PedidoRespuestaDto?> CrearAsync(int clienteId, CrearPedidoDto solicitud)
    {
        await using var transaccion = await context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
        var clienteExiste = await context.Clientes.AnyAsync(cliente => cliente.IdCliente == clienteId);
        if (!clienteExiste)
        {
            return null;
        }

        var mesa = await context.Mesas.SingleOrDefaultAsync(m => m.IdMesa == solicitud.IdMesa && m.Estado == "Disponible");
        if (mesa is null)
        {
            throw new InvalidOperationException("La mesa seleccionada no está disponible.");
        }

        var idsProductos = solicitud.Productos.Select(linea => linea.IdProducto).Distinct().ToList();
        var productos = await context.Productos.Where(producto => producto.Activo && idsProductos.Contains(producto.IdProducto)).ToDictionaryAsync(producto => producto.IdProducto);

        if (productos.Count != idsProductos.Count)
        {
            throw new InvalidOperationException("Uno o más productos ya no están disponibles.");
        }

        var pedido = new Pedidos
        {
            IdCliente = clienteId,
            IdMesa = solicitud.IdMesa,
            Fecha = DateTime.Now,
            Estado = "Pendiente",
            Total = solicitud.Productos.Sum(linea => productos[linea.IdProducto].Precio * linea.Cantidad)
        };

        var detalles = solicitud.Productos.Select(linea => new DetallePedido
        {
            IdPedidoNavigation = pedido,
            IdProducto = linea.IdProducto,
            Cantidad = linea.Cantidad,
            PrecioUnitario = productos[linea.IdProducto].Precio
        }).ToList();

        pedido.DetallePedido = detalles;
        context.Pedidos.Add(pedido);
        await context.SaveChangesAsync();
        await transaccion.CommitAsync();

        return new PedidoRespuestaDto(pedido.IdPedido, pedido.Fecha, pedido.Estado, pedido.Total, mesa.Numero,
            detalles.Select(detalle => new LineaPedidoRespuestaDto(productos[detalle.IdProducto].Nombre, detalle.Cantidad, detalle.PrecioUnitario, detalle.PrecioUnitario * detalle.Cantidad)).ToList());
    }
}
