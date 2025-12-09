using ClosedXML.Excel;
using FinanHelp.ViewModels;
using System.IO;
using FinanHelp.Data;
using FinanHelp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FinanHelp.Controllers
{
    [Authorize] // Candado general: Solo logueados (Admin o Cliente)
    public class UsuariosController : Controller
    {
        private readonly FinanHelpContext _context;

        public UsuariosController(FinanHelpContext context)
        {
            _context = context;
        }

        // GET: Usuarios (Perfil o Lista Completa)
        public async Task<IActionResult> Index()
        {
            // 1. Obtener datos de la Cookie (Claims)
            var idUsuarioClaim = User.Claims.FirstOrDefault(c => c.Type == "IdUsuario")?.Value;

            if (User.IsInRole("Admin"))
            {
                // Admin: Ve TODOS los usuarios
                return View(await _context.Usuario.ToListAsync());
            }
            else if (User.IsInRole("Cliente") && idUsuarioClaim != null)
            {
                // Cliente: Solo ve SU propio registro (Perfil)
                var idUsuario = int.Parse(idUsuarioClaim);
                var misDatos = await _context.Usuario
                    .Where(u => u.IdUsuario == idUsuario)
                    .ToListAsync();

                return View(misDatos);
            }

            // Si algo falla, pa' fuera
            return RedirectToAction("Index", "Home");
        }

        // GET: Usuarios/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            // Seguridad: Si soy cliente, no puedo ver detalles de otro ID
            var idLogueado = User.Claims.FirstOrDefault(c => c.Type == "IdUsuario")?.Value;
            if (!User.IsInRole("Admin") && id.ToString() != idLogueado)
            {
                return Forbid(); // Acceso Denegado
            }

            var usuario = await _context.Usuario
                .FirstOrDefaultAsync(m => m.IdUsuario == id);

            if (usuario == null) return NotFound();

            return View(usuario);
        }

        // GET: Usuarios/Create
        [AllowAnonymous]
        public IActionResult Create()
        {
            // Si estoy logueado Y NO SOY ADMIN, me saca (porque soy un cliente intentando registrarme de nuevo)
            if (User.Identity.IsAuthenticated && !User.IsInRole("Admin"))
            {
                return RedirectToAction("Index");
            }

            // Si soy Admin (logueado) O soy un visitante anónimo, me deja pasar
            return View();
        }


        // POST: Usuarios/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [AllowAnonymous]
        public async Task<IActionResult> Create([Bind("IdUsuario,Nombres,Apellidos,TipoDocumento,NumeroDocumento,Correo,Clave,Ocupacion,PrefijoPais,Telefono,FechaNacimiento,NivelIngresos")] Usuario usuario)
        {
            if (ModelState.IsValid)
            {
                usuario.Rol = "Cliente"; // Por defecto
                usuario.EstadoUsuario = "Activo";
                usuario.FechaRegistro = DateTime.Now;

                _context.Add(usuario);
                await _context.SaveChangesAsync();

                // SI ES ADMIN EL QUE CREA -> Vuelve a la lista
                if (User.IsInRole("Admin"))
                {
                    return RedirectToAction(nameof(Index));
                }

                // SI ES VISITANTE -> Va al Login
                TempData["RegistroExitoso"] = "¡Registro exitoso! Por favor inicia sesión.";
                return RedirectToAction("Index", "Home");
            }
            return View(usuario);
        }


        // GET: Usuarios/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var idLogueado = User.Claims.FirstOrDefault(c => c.Type == "IdUsuario")?.Value;
            if (!User.IsInRole("Admin") && id.ToString() != idLogueado) return Forbid();

            var usuario = await _context.Usuario.FindAsync(id);
            if (usuario == null) return NotFound();

            return View(usuario);
        }

        // POST: Usuarios/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdUsuario,Nombres,Apellidos,TipoDocumento,NumeroDocumento,Correo,Clave,Ocupacion,PrefijoPais,Telefono,FechaNacimiento,NivelIngresos,Rol,EstadoUsuario")] Usuario usuario)
        {
            if (id != usuario.IdUsuario) return NotFound();

            var idLogueado = User.Claims.FirstOrDefault(c => c.Type == "IdUsuario")?.Value;
            if (!User.IsInRole("Admin") && id.ToString() != idLogueado) return Forbid();

            // Si es Cliente, quitamos validación de Rol/Estado porque no los envía el form
            if (!User.IsInRole("Admin"))
            {
                ModelState.Remove("Rol");
                ModelState.Remove("EstadoUsuario");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Recuperamos solo para restaurar fechas y rol (si es cliente)
                    var usuarioOriginal = await _context.Usuario.AsNoTracking().FirstOrDefaultAsync(u => u.IdUsuario == id);

                    if (!User.IsInRole("Admin"))
                    {
                        usuario.Rol = usuarioOriginal.Rol;
                        usuario.EstadoUsuario = usuarioOriginal.EstadoUsuario;
                    }

                    usuario.FechaRegistro = usuarioOriginal.FechaRegistro;
                    usuario.FechaUltimoAcceso = usuarioOriginal.FechaUltimoAcceso;

                    _context.Update(usuario);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!UsuarioExists(usuario.IdUsuario)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(usuario);
        }

        // GET: Usuarios/Delete/5 (SOLO ADMIN)
        [Authorize(Roles = "Admin")] // <--- Solo el jefe borra gente
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var usuario = await _context.Usuario
                .FirstOrDefaultAsync(m => m.IdUsuario == id);
            if (usuario == null) return NotFound();

            return View(usuario);
        }

        // POST: Usuarios/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var usuario = await _context.Usuario.FindAsync(id);
            if (usuario != null)
            {
                _context.Usuario.Remove(usuario);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool UsuarioExists(int id)
        {
            return _context.Usuario.Any(e => e.IdUsuario == id);
        }







        // GET: Usuarios/Reporte
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Reporte()
        {
            var reporte = await _context.Usuario
                .Include(u => u.Cuenta)
                .Select(u => new ReporteUsuarioViewModel
                {
                    NombreCompleto = u.Nombres + " " + u.Apellidos,
                    Correo = u.Correo,
                    TotalCuentas = u.Cuenta.Count,
                    // Sumamos el saldo de todas las cuentas activas del usuario
                    SaldoTotal = u.Cuenta.Sum(c => c.SaldoActual ?? 0),
                    TiposCuenta = string.Join(", ", u.Cuenta.Select(c => c.TipoCuenta).Distinct())
                }).ToListAsync();

            return View(reporte);
        }

        // GET: Usuarios/ExportarExcel
        [Authorize(Roles = "Admin")]
        public IActionResult ExportarExcel()
        {
            var reporte = _context.Usuario
                .Include(u => u.Cuenta)
                .Select(u => new ReporteUsuarioViewModel
                {
                    NombreCompleto = u.Nombres + " " + u.Apellidos,
                    Correo = u.Correo,
                    TotalCuentas = u.Cuenta.Count,
                    SaldoTotal = u.Cuenta.Sum(c => c.SaldoActual ?? 0),
                    TiposCuenta = string.Join(", ", u.Cuenta.Select(c => c.TipoCuenta).Distinct())
                }).ToList();

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Usuarios y Saldos");
                var fila = 1;

                // Encabezados con estilo
                var headerRow = worksheet.Row(1);
                headerRow.Style.Font.Bold = true;
                headerRow.Style.Fill.BackgroundColor = XLColor.FromHtml("#FFC107"); // Tu amarillo
                headerRow.Style.Font.FontColor = XLColor.Black;

                worksheet.Cell(fila, 1).Value = "Usuario";
                worksheet.Cell(fila, 2).Value = "Correo";
                worksheet.Cell(fila, 3).Value = "Cant. Cuentas";
                worksheet.Cell(fila, 4).Value = "Saldo Total";
                worksheet.Cell(fila, 5).Value = "Tipos de Cuenta";

                foreach (var item in reporte)
                {
                    fila++;
                    worksheet.Cell(fila, 1).Value = item.NombreCompleto;
                    worksheet.Cell(fila, 2).Value = item.Correo;
                    worksheet.Cell(fila, 3).Value = item.TotalCuentas;
                    worksheet.Cell(fila, 4).Value = item.SaldoTotal;
                    worksheet.Cell(fila, 4).Style.NumberFormat.Format = "$ #,##0.00"; // Formato moneda
                    worksheet.Cell(fila, 5).Value = item.TiposCuenta;
                }

                worksheet.Columns().AdjustToContents(); // Autoajustar ancho

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var contenido = stream.ToArray();
                    return File(
                        contenido,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        $"Reporte_Usuarios_{DateTime.Now:yyyyMMdd}.xlsx"
                    );
                }
            }
        }
    }
}
