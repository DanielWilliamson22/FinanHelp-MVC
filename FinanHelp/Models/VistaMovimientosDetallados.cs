using System;
using System.Collections.Generic;

namespace FinanHelp.Models;

public partial class VistaMovimientosDetallados
{
    public long IdMovimiento { get; set; }

    public DateTime? FechaMovimiento { get; set; }

    public string? UsuarioCompleto { get; set; }

    public string CuentaAfectada { get; set; } = null!;

    public string NombreCategoria { get; set; } = null!;

    public string TipoOperacion { get; set; } = null!;

    public string? Descripcion { get; set; }

    public string? Beneficiario { get; set; }

    public decimal Monto { get; set; }

    public string? PeriodoMes { get; set; }
}
