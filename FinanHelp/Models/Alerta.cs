using System;
using System.Collections.Generic;

namespace FinanHelp.Models;

public partial class Alerta
{
    public int IdAlerta { get; set; }

    public string TituloAlerta { get; set; } = null!;

    public string MensajeAlerta { get; set; } = null!;

    public DateTime? FechaCreacion { get; set; }

    public bool Leido { get; set; } = false;

    public string? TipoAlerta { get; set; }

    public int IdUsuario { get; set; }

    public int? IdMeta { get; set; }

    public int? IdPresupuesto { get; set; }

    public int? IdDeuda { get; set; }

    public virtual Deuda? IdDeudaNavigation { get; set; }

    public virtual Meta? IdMetaNavigation { get; set; }

    public virtual Presupuesto? IdPresupuestoNavigation { get; set; }

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
}
