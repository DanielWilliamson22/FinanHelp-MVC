using System;
using System.Collections.Generic;

namespace FinanHelp.Models;

public partial class Presupuesto
{
    public int IdPresupuesto { get; set; }

    public string? NombrePresupuesto { get; set; }

    public decimal MontoLimite { get; set; }

    public decimal? MontoGastadoActual { get; set; }

    public DateOnly FechaInicio { get; set; }

    public DateOnly FechaFin { get; set; }

    public int? PorcentajeAlerta { get; set; }

    public int? IdCategoria { get; set; }

    public int IdUsuario { get; set; }

    public virtual ICollection<Alerta> Alerta { get; set; } = new List<Alerta>();

    public virtual Categoria? IdCategoriaNavigation { get; set; }

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
}
