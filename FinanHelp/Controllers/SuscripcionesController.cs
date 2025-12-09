using FinanHelp.Data;
using FinanHelp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FinanHelp.Controllers
{
    [Authorize] // Candado General
    public class SuscripcionesController : Controller
    {
        private readonly FinanHelpContext _context;

        public SuscripcionesController(FinanHelpContext context)
        {
            _context = context;
        }

        // GET: Suscripciones
        public async Task<IActionResult> Index()
        {
            var idUsuarioClaim = User.Claims.FirstOrDefault(c => c.Type == "IdUsuario")?.Value;
            IQueryable<Suscripcion> query = _context.Suscripcion.Include(s => s.IdUsuarioNavigation);

            if (!User.IsInRole("Admin") && idUsuarioClaim != null)
            {
                // FILTRO: Cliente solo ve lo suyo
                var idUsuario = int.Parse(idUsuarioClaim);
                query = query.Where(s => s.IdUsuario == idUsuario);
            }

            return View(await query.ToListAsync());
        }

        // GET: Suscripciones/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var suscripcion = await _context.Suscripcion
                .Include(s => s.IdUsuarioNavigation)
                .FirstOrDefaultAsync(m => m.IdSuscripcion == id);

            if (suscripcion == null) return NotFound();

            // SEGURIDAD
            if (!EsMioOSoyAdmin(suscripcion.IdUsuario)) return Forbid();

            return View(suscripcion);
        }

        // GET: Suscripciones/Create
        public IActionResult Create()
        {
            if (User.IsInRole("Admin"))
            {
                // Admin puede crearle a cualquiera
                ViewData["IdUsuario"] = new SelectList(_context.Usuario, "IdUsuario", "Nombres"); // Mejor mostrar nombres que IDs
            }
            return View();
        }

        // POST: Suscripciones/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdSuscripcion,NombreServicio,Monto,DiaPago,IdUsuario")] Suscripcion suscripcion)
        {
            ModelState.Remove("IdUsuario");
            ModelState.Remove("IdUsuarioNavigation");

            if (ModelState.IsValid)
            {
                // ASIGNACIÓN AUTOMÁTICA DE DUEÑO
                if (!User.IsInRole("Admin"))
                {
                    // Si soy cliente, me la asigno a mí mismo (ignoro lo que venga del form)
                    var idPropio = int.Parse(User.Claims.First(c => c.Type == "IdUsuario").Value);
                    suscripcion.IdUsuario = idPropio;
                }

                _context.Add(suscripcion);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            if (User.IsInRole("Admin"))
            {
                ViewData["IdUsuario"] = new SelectList(_context.Usuario, "IdUsuario", "Nombres", suscripcion.IdUsuario);
            }
            return View(suscripcion);
        }

        // GET: Suscripciones/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var suscripcion = await _context.Suscripcion.FindAsync(id);
            if (suscripcion == null) return NotFound();

            // SEGURIDAD
            if (!EsMioOSoyAdmin(suscripcion.IdUsuario)) return Forbid();

            if (User.IsInRole("Admin"))
            {
                ViewData["IdUsuario"] = new SelectList(_context.Usuario, "IdUsuario", "Nombres", suscripcion.IdUsuario);
            }
            return View(suscripcion);
        }

        // POST: Suscripciones/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdSuscripcion,NombreServicio,Monto,DiaPago,IdUsuario")] Suscripcion suscripcion)
        {
            if (id != suscripcion.IdSuscripcion) return NotFound();

            ModelState.Remove("IdUsuario");
            ModelState.Remove("IdUsuarioNavigation");

            // SEGURIDAD (Validar antes de guardar)
            // Recuperamos el original para ver de quién era realmente
            var original = await _context.Suscripcion.AsNoTracking().FirstOrDefaultAsync(s => s.IdSuscripcion == id);
            if (original == null) return NotFound();

            if (!EsMioOSoyAdmin(original.IdUsuario)) return Forbid();

            if (ModelState.IsValid)
            {
                try
                {
                    if (!User.IsInRole("Admin"))
                    {
                        // Cliente no puede cambiar el dueño
                        suscripcion.IdUsuario = original.IdUsuario;
                    }
                    _context.Update(suscripcion);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SuscripcionExists(suscripcion.IdSuscripcion)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }

            if (User.IsInRole("Admin"))
            {
                ViewData["IdUsuario"] = new SelectList(_context.Usuario, "IdUsuario", "Nombres", suscripcion.IdUsuario);
            }
            return View(suscripcion);
        }

        // GET: Suscripciones/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var suscripcion = await _context.Suscripcion
                .Include(s => s.IdUsuarioNavigation)
                .FirstOrDefaultAsync(m => m.IdSuscripcion == id);

            if (suscripcion == null) return NotFound();

            // SEGURIDAD
            if (!EsMioOSoyAdmin(suscripcion.IdUsuario)) return Forbid();

            return View(suscripcion);
        }

        // POST: Suscripciones/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var suscripcion = await _context.Suscripcion.FindAsync(id);

            // SEGURIDAD FINAL
            if (suscripcion != null)
            {
                if (!EsMioOSoyAdmin(suscripcion.IdUsuario)) return Forbid();

                _context.Suscripcion.Remove(suscripcion);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool SuscripcionExists(int id)
        {
            return _context.Suscripcion.Any(e => e.IdSuscripcion == id);
        }

        // Helper para no repetir código de seguridad
        private bool EsMioOSoyAdmin(int idDuenoRecurso)
        {
            if (User.IsInRole("Admin")) return true;

            var idLogueado = User.Claims.FirstOrDefault(c => c.Type == "IdUsuario")?.Value;
            return idLogueado != null && int.Parse(idLogueado) == idDuenoRecurso;
        }
    }
}
