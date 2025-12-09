using System;
using System.Collections.Generic;

namespace FinanHelp.Models;

public partial class Meta
{
    public int IdMeta { get; set; }

    public string NombreMeta { get; set; } = null!;

    public string? DescripcionMeta { get; set; }

    public decimal MontoObjetivo { get; set; }

    public decimal? MontoAhorrado { get; set; }

    public DateOnly FechaLimite { get; set; }

    public string? Prioridad { get; set; }

    public string? EstadoMeta { get; set; }

    public int IdUsuario { get; set; }

    public virtual ICollection<Alerta> Alerta { get; set; } = new List<Alerta>();

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
}
