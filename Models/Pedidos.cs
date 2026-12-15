using System;
using System.Collections.Generic;

namespace CafeteriaQr.Api.Models;

public partial class Pedidos
{
    public int IdPedido { get; set; }

    public int IdCliente { get; set; }

    public int? IdMesa { get; set; }

    public DateTime Fecha { get; set; }

    public decimal Total { get; set; }

    public string Estado { get; set; } = null!;

    public virtual ICollection<DetallePedido> DetallePedido { get; set; } = new List<DetallePedido>();

    public virtual Clientes IdClienteNavigation { get; set; } = null!;

    public virtual Mesas? IdMesaNavigation { get; set; }
}
