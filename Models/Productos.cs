using System;
using System.Collections.Generic;

namespace CafeteriaQr.Api.Models;

public partial class Productos
{
    public int IdProducto { get; set; }

    public bool Activo { get; set; } = true;

    public string? ImagenRuta { get; set; }

    public string Nombre { get; set; } = null!;

    public decimal Precio { get; set; }

    public int IdCategoria { get; set; }

    public virtual ICollection<DetallePedido> DetallePedido { get; set; } = new List<DetallePedido>();

    public virtual Categorias IdCategoriaNavigation { get; set; } = null!;
}
