using System;
using System.Collections.Generic;

namespace FinanHelp.Models;

public partial class Movimiento
{
    public long IdMovimiento { get; set; }

    public decimal Monto { get; set; }

    public DateTime? FechaMovimiento { get; set; }

    public string? Descripcion { get; set; }

    public string? Beneficiario { get; set; }

    public int IdCuenta { get; set; }

    public int IdCategoria { get; set; }

    public int IdUsuario { get; set; }

    public virtual Categoria IdCategoriaNavigation { get; set; } = null!;

    public virtual Cuenta IdCuentaNavigation { get; set; } = null!;

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;
}
