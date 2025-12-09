using FinanHelp.Data;
using FinanHelp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FinanHelp.Controllers
{
    [Authorize]
    public class CuentasController : Controller
    {
        private readonly FinanHelpContext _context;

        public CuentasController(FinanHelpContext context)
        {
            _context = context;
        }

        // GET: Cuentas
        public async Task<IActionResult> Index()
        {
            var idUsuarioClaim = User.Claims.FirstOrDefault(c => c.Type == "IdUsuario")?.Value;
            IQueryable<Cuenta> query = _context.Cuenta.Include(c => c.IdUsuarioNavigation);

            if (!User.IsInRole("Admin") && idUsuarioClaim != null)
            {
                var idUsuario = int.Parse(idUsuarioClaim);
                query = query.Where(c => c.IdUsuario == idUsuario);
            }

            return View(await query.ToListAsync());
        }

        // GET: Cuentas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var cuenta = await _context.Cuenta
                .Include(c => c.IdUsuarioNavigation)
                .FirstOrDefaultAsync(m => m.IdCuenta == id);

            if (cuenta == null) return NotFound();

            // SEGURIDAD
            if (!EsMioOSoyAdmin(cuenta.IdUsuario)) return Forbid();

            return View(cuenta);
        }

        // GET: Cuentas/Create
        public IActionResult Create()
        {
            if (User.IsInRole("Admin"))
            {
                ViewData["IdUsuario"] = new SelectList(_context.Usuario, "IdUsuario", "Nombres");
            }
            return View();
        }

        // POST: Cuentas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdCuenta,NombrePersonalizado,EntidadFinanciera,NumeroCuentaBancaria,SaldoActual,TipoCuenta,EstadoCuenta,IdUsuario")] Cuenta cuenta)
        {
            // 1. LÓGICA DE ASIGNACIÓN (ANTES de validar)
            if (!User.IsInRole("Admin"))
            {
                var idPropio = int.Parse(User.Claims.First(c => c.Type == "IdUsuario").Value);
                cuenta.IdUsuario = idPropio;

                // 2. ELIMINAR EL ERROR DE VALIDACIÓN
                // Como el dato no vino del formulario, el sistema cree que es un error.
                // Lo borramos porque ya lo acabamos de corregir manualmente arriba.
                ModelState.Remove("IdUsuario");
            }
            cuenta.EstadoCuenta = "Activa";
            // 3. ELIMINAR ERROR DE NAVEGACIÓN (Común en .NET 6/8)
            // Si usas <Nullable>enable</Nullable>, el sistema se quejará de que 
            // IdUsuarioNavigation es null. Hay que ignorarlo.
            ModelState.Remove("IdUsuarioNavigation");

            // 4. AHORA SÍ, VERIFICAR
            if (ModelState.IsValid)
            {
                _context.Add(cuenta);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            if (User.IsInRole("Admin"))
            {
                ViewData["IdUsuario"] = new SelectList(_context.Usuario, "IdUsuario", "Nombres", cuenta.IdUsuario);
            }
            return View(cuenta);
        }


        // GET: Cuentas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var cuenta = await _context.Cuenta.FindAsync(id);
            if (cuenta == null) return NotFound();

            // SEGURIDAD
            if (!EsMioOSoyAdmin(cuenta.IdUsuario)) return Forbid();

            if (User.IsInRole("Admin"))
            {
                ViewData["IdUsuario"] = new SelectList(_context.Usuario, "IdUsuario", "Nombres", cuenta.IdUsuario);
            }
            return View(cuenta);
        }

        // POST: Cuentas/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdCuenta,NombrePersonalizado,EntidadFinanciera,NumeroCuentaBancaria,SaldoActual,TipoCuenta,EstadoCuenta,IdUsuario")] Cuenta cuenta)
        {
            if (id != cuenta.IdCuenta) return NotFound();

            // SEGURIDAD
            var original = await _context.Cuenta.AsNoTracking().FirstOrDefaultAsync(c => c.IdCuenta == id);
            if (original == null) return NotFound();

            if (!EsMioOSoyAdmin(original.IdUsuario)) return Forbid();

            if (ModelState.IsValid)
            {
                try
                {
                    if (!User.IsInRole("Admin"))
                    {
                        cuenta.IdUsuario = original.IdUsuario;
                    }
                    _context.Update(cuenta);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CuentaExists(cuenta.IdCuenta)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }

            if (User.IsInRole("Admin"))
            {
                ViewData["IdUsuario"] = new SelectList(_context.Usuario, "IdUsuario", "Nombres", cuenta.IdUsuario);
            }
            return View(cuenta);
        }

        // GET: Cuentas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var cuenta = await _context.Cuenta
                .Include(c => c.IdUsuarioNavigation)
                .FirstOrDefaultAsync(m => m.IdCuenta == id);

            if (cuenta == null) return NotFound();

            // SEGURIDAD
            if (!EsMioOSoyAdmin(cuenta.IdUsuario)) return Forbid();

            return View(cuenta);
        }

        // POST: Cuentas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var cuenta = await _context.Cuenta.FindAsync(id);
            if (cuenta != null)
            {
                if (!EsMioOSoyAdmin(cuenta.IdUsuario)) return Forbid();

                _context.Cuenta.Remove(cuenta);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool CuentaExists(int id)
        {
            return _context.Cuenta.Any(e => e.IdCuenta == id);
        }

        private bool EsMioOSoyAdmin(int idDuenoRecurso)
        {
            if (User.IsInRole("Admin")) return true;
            var idLogueado = User.Claims.FirstOrDefault(c => c.Type == "IdUsuario")?.Value;
            return idLogueado != null && int.Parse(idLogueado) == idDuenoRecurso;
        }
    }
}
