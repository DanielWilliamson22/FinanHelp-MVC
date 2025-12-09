using System;
using System.Collections.Generic;

namespace FinanHelp.Models;

public partial class Logro
{
    public int IdLogro { get; set; }

    public string TituloLogro { get; set; } = null!;

    public string? DescripcionLogro { get; set; }

    public int? PuntosOtorgados { get; set; }

    public DateTime? FechaObtencion { get; set; }

    public int IdUsuario { get; set; }

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
}
