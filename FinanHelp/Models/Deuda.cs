using System;
using System.Collections.Generic;

namespace FinanHelp.Models;

public partial class Deuda
{
    public int IdDeuda { get; set; }

    public string NombreDeuda { get; set; } = null!;

    public string? DescripcionDeuda { get; set; }

    public string? Acreedor { get; set; }

    public decimal MontoTotal { get; set; }

    public decimal SaldoPendiente { get; set; }

    public int? DiaCortePago { get; set; }

    public DateOnly? FechaInicioDeuda { get; set; }

    public DateOnly? FechaLimiteTotal { get; set; }

    public string? EstadoDeuda { get; set; }

    public int IdUsuario { get; set; }

    public virtual ICollection<Alerta> Alerta { get; set; } = new List<Alerta>();

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
}
