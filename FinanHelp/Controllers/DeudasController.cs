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
    public class DeudasController : Controller
    {
        private readonly FinanHelpContext _context;

        public DeudasController(FinanHelpContext context)
        {
            _context = context;
        }

        // GET: Deudas
        public async Task<IActionResult> Index()
        {
            var idUsuarioClaim = User.Claims.FirstOrDefault(c => c.Type == "IdUsuario")?.Value;
            IQueryable<Deuda> query = _context.Deuda.Include(d => d.IdUsuarioNavigation);

            if (!User.IsInRole("Admin") && idUsuarioClaim != null)
            {
                var idUsuario = int.Parse(idUsuarioClaim);
                query = query.Where(d => d.IdUsuario == idUsuario);
            }

            return View(await query.ToListAsync());
        }

        // GET: Deudas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var deuda = await _context.Deuda
                .Include(d => d.IdUsuarioNavigation)
                .FirstOrDefaultAsync(m => m.IdDeuda == id);

            if (deuda == null) return NotFound();

            // SEGURIDAD
            if (!EsMioOSoyAdmin(deuda.IdUsuario)) return Forbid();

            return View(deuda);
        }

        // GET: Deudas/Create
        public IActionResult Create()
        {
            if (User.IsInRole("Admin"))
            {
                ViewData["IdUsuario"] = new SelectList(_context.Usuario, "IdUsuario", "Nombres");
            }
            return View();
        }

        // POST: Deudas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdDeuda,NombreDeuda,DescripcionDeuda,Acreedor,MontoTotal,SaldoPendiente,DiaCortePago,FechaInicioDeuda,FechaLimiteTotal,EstadoDeuda,IdUsuario")] Deuda deuda)
        {
            ModelState.Remove("IdUsuario");
            ModelState.Remove("IdUsuarioNavigation");
            ModelState.Remove("Alerta");

            if (deuda.SaldoPendiente > deuda.MontoTotal)
            {
                ModelState.AddModelError("SaldoPendiente", "El saldo pendiente no puede ser mayor al monto total de la deuda.");
            }
            if (ModelState.IsValid)
            {
                // ASIGNACIÓN AUTOMÁTICA
                if (!User.IsInRole("Admin"))
                {
                    var idPropio = int.Parse(User.Claims.First(c => c.Type == "IdUsuario").Value);
                    deuda.IdUsuario = idPropio;
                }
                if (string.IsNullOrEmpty(deuda.EstadoDeuda))
                {
                    deuda.EstadoDeuda = "Activa";
                }

                _context.Add(deuda);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            if (User.IsInRole("Admin"))
            {
                ViewData["IdUsuario"] = new SelectList(_context.Usuario, "IdUsuario", "Nombres", deuda.IdUsuario);
            }
            return View(deuda);
        }

        // GET: Deudas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var deuda = await _context.Deuda.FindAsync(id);
            if (deuda == null) return NotFound();

            // SEGURIDAD
            if (!EsMioOSoyAdmin(deuda.IdUsuario)) return Forbid();

            if (User.IsInRole("Admin"))
            {
                ViewData["IdUsuario"] = new SelectList(_context.Usuario, "IdUsuario", "Nombres", deuda.IdUsuario);
            }
            return View(deuda);
        }

        // POST: Deudas/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdDeuda,NombreDeuda,DescripcionDeuda,Acreedor,MontoTotal,SaldoPendiente,DiaCortePago,FechaInicioDeuda,FechaLimiteTotal,EstadoDeuda,IdUsuario")] Deuda deuda)
        {
            if (id != deuda.IdDeuda) return NotFound();

            ModelState.Remove("IdUsuario");
            ModelState.Remove("IdUsuarioNavigation");
            ModelState.Remove("Alerta");

            // SEGURIDAD
            var original = await _context.Deuda.AsNoTracking().FirstOrDefaultAsync(d => d.IdDeuda == id);
            if (original == null) return NotFound();

            if (!EsMioOSoyAdmin(original.IdUsuario)) return Forbid();

            if (deuda.SaldoPendiente > deuda.MontoTotal)
            {
                ModelState.AddModelError("SaldoPendiente", "El saldo pendiente no puede ser mayor al monto total de la deuda.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    if (!User.IsInRole("Admin"))
                    {
                        deuda.IdUsuario = original.IdUsuario;
                    }
                    _context.Update(deuda);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DeudaExists(deuda.IdDeuda)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }

            if (User.IsInRole("Admin"))
            {
                ViewData["IdUsuario"] = new SelectList(_context.Usuario, "IdUsuario", "Nombres", deuda.IdUsuario);
            }
            return View(deuda);
        }

        // GET: Deudas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var deuda = await _context.Deuda
                .Include(d => d.IdUsuarioNavigation)
                .FirstOrDefaultAsync(m => m.IdDeuda == id);

            if (deuda == null) return NotFound();

            // SEGURIDAD
            if (!EsMioOSoyAdmin(deuda.IdUsuario)) return Forbid();

            return View(deuda);
        }

        // POST: Deudas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var deuda = await _context.Deuda.FindAsync(id);
            if (deuda != null)
            {
                if (!EsMioOSoyAdmin(deuda.IdUsuario)) return Forbid();

                _context.Deuda.Remove(deuda);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool DeudaExists(int id)
        {
            return _context.Deuda.Any(e => e.IdDeuda == id);
        }

        private bool EsMioOSoyAdmin(int idDuenoRecurso)
        {
            if (User.IsInRole("Admin")) return true;
            var idLogueado = User.Claims.FirstOrDefault(c => c.Type == "IdUsuario")?.Value;
            return idLogueado != null && int.Parse(idLogueado) == idDuenoRecurso;
        }
    }
}
