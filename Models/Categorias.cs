using System;
using System.Collections.Generic;

namespace CafeteriaQr.Api.Models;

public partial class Categorias
{
    public int IdCategoria { get; set; }

    public string Nombre { get; set; } = null!;

    public virtual ICollection<Productos> Productos { get; set; } = new List<Productos>();
}
