using System;
using System.Collections.Generic;

namespace FinanHelp.Models;

public partial class Cuenta
{
    public int IdCuenta { get; set; }

    public string NombrePersonalizado { get; set; } = null!;

    public string? EntidadFinanciera { get; set; }

    public string? NumeroCuentaBancaria { get; set; }

    public decimal? SaldoActual { get; set; }

    public string TipoCuenta { get; set; } = null!;

    public string? EstadoCuenta { get; set; }

    public int IdUsuario { get; set; }

    public virtual Usuario IdUsuarioNavigation { get; set; } = null!;

    public virtual ICollection<Movimiento> Movimiento { get; set; } = new List<Movimiento>();
}
