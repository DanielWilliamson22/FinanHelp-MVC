namespace FinanHelp.ViewModels
{
    public class ReporteUsuarioViewModel
    {
        public string NombreCompleto { get; set; }
        public string Correo { get; set; }
        public int TotalCuentas { get; set; }
        public decimal SaldoTotal { get; set; } // Nuevo dato útil
        public string TiposCuenta { get; set; }
    }
}
