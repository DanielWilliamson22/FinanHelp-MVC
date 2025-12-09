using System;
using System.Collections.Generic;

namespace FinanHelp.Models;

public partial class VistaEstadoFinanciero
{
    public int? IdUsuario { get; set; }

    public string? Nombres { get; set; }

    public string? Apellidos { get; set; }

    public decimal? TotalActivos { get; set; }

    public decimal? TotalPasivos { get; set; }

    public decimal? PatrimonioNeto { get; set; }
}
