using System.ComponentModel.DataAnnotations;

namespace CafeteriaQr.Api.DTOs;

public class CrearPedidoDto
{
    [Range(1, int.MaxValue)]
    public int IdMesa { get; set; }

    [Required, MinLength(1)]
    public List<LineaPedidoDto> Productos { get; set; } = [];
}

public class LineaPedidoDto
{
    [Range(1, int.MaxValue)]
    public int IdProducto { get; set; }

    [Range(1, int.MaxValue)]
    public int Cantidad { get; set; }
}

public record LineaPedidoRespuestaDto(string Producto, int Cantidad, decimal PrecioUnitario, decimal Total);

public record PedidoRespuestaDto(int Id, DateTime Fecha, string Estado, decimal Total, int? Mesa, IReadOnlyCollection<LineaPedidoRespuestaDto> Productos);
