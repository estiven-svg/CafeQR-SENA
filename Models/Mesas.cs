using System;
using System.Collections.Generic;

namespace CafeteriaQr.Api.Models;

public partial class Mesas
{
    public int IdMesa { get; set; }

    public int Numero { get; set; }

    public int Capacidad { get; set; }

    public string Estado { get; set; } = null!;

    public virtual ICollection<Pedidos> Pedidos { get; set; } = new List<Pedidos>();
}
