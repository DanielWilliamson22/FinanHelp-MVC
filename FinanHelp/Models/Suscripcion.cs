using System;
using System.Collections.Generic;

namespace FinanHelp.Models;

public partial class Suscripcion
{
    public int IdSuscripcion { get; set; }

    public string NombreServicio { get; set; } = null!;

    public decimal Monto { get; set; }

    public int DiaPago { get; set; }

    public int IdUsuario { get; set; }

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
}
