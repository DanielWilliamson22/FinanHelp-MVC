using System;
using System.Collections.Generic;

namespace FinanHelp.Models;

public partial class Categoria
{
    public int IdCategoria { get; set; }

    public string NombreCategoria { get; set; } = null!;

    public string TipoOperacion { get; set; } = null!;

    public virtual ICollection<Movimiento> Movimiento { get; set; } = new List<Movimiento>();

    public virtual ICollection<Presupuesto> Presupuesto { get; set; } = new List<Presupuesto>();
}
