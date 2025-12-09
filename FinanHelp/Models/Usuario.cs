using System;
using System.Collections.Generic;

namespace FinanHelp.Models;

public partial class Usuario
{
    public int IdUsuario { get; set; }

    public string Nombres { get; set; } = null!;

    public string Apellidos { get; set; } = null!;

    public string? TipoDocumento { get; set; }

    public string NumeroDocumento { get; set; } = null!;

    public string Correo { get; set; } = null!;

    public string Clave { get; set; } = null!;

    public string? Ocupacion { get; set; }

    public string? PrefijoPais { get; set; }

    public long? Telefono { get; set; }

    public DateOnly? FechaNacimiento { get; set; }

    public decimal? NivelIngresos { get; set; }

    public string? Rol { get; set; }

    public string? EstadoUsuario { get; set; }

    public DateTime? FechaRegistro { get; set; }

    public DateTime? FechaUltimoAcceso { get; set; }

    public virtual ICollection<Alerta> Alerta { get; set; } = new List<Alerta>();

    public virtual ICollection<Cuenta> Cuenta { get; set; } = new List<Cuenta>();

    public virtual ICollection<Deuda> Deuda { get; set; } = new List<Deuda>();

    public virtual ICollection<Logro> Logro { get; set; } = new List<Logro>();

    public virtual ICollection<Meta> Meta { get; set; } = new List<Meta>();

    public virtual ICollection<Movimiento> Movimiento { get; set; } = new List<Movimiento>();

    public virtual ICollection<Presupuesto> Presupuesto { get; set; } = new List<Presupuesto>();

    public virtual ICollection<Suscripcion> Suscripcion { get; set; } = new List<Suscripcion>();
}
