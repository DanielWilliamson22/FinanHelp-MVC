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
    public class LogrosController : Controller
    {
        private readonly FinanHelpContext _context;

        public LogrosController(FinanHelpContext context)
        {
            _context = context;
        }

        // GET: Logros (Todos pueden ver, pero filtrado)
        public async Task<IActionResult> Index()
        {
            var idUsuarioClaim = User.Claims.FirstOrDefault(c => c.Type == "IdUsuario")?.Value;
            IQueryable<Logro> query = _context.Logro.Include(l => l.IdUsuarioNavigation);

            if (!User.IsInRole("Admin") && idUsuarioClaim != null)
            {
                // Cliente solo ve sus medallas
                var idUsuario = int.Parse(idUsuarioClaim);
                query = query.Where(l => l.IdUsuario == idUsuario);
            }

            return View(await query.ToListAsync());
        }

        // GET: Logros/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var logro = await _context.Logro
                .Include(l => l.IdUsuarioNavigation)
                .FirstOrDefaultAsync(m => m.IdLogro == id);

            if (logro == null) return NotFound();

            // SEGURIDAD
            if (!EsMioOSoyAdmin(logro.IdUsuario)) return Forbid();

            return View(logro);
        }

        // ---------------------------------------------------------
        // ZONA RESTRINGIDA: Solo Admin puede OTORGAR logros
        // ---------------------------------------------------------

        // GET: Logros/Create
        [Authorize(Roles = "Admin")] // <--- CANDADO FUERTE
        public IActionResult Create()
        {
            // Admin elige a quién premiar
            ViewData["IdUsuario"] = new SelectList(_context.Usuario, "IdUsuario", "Nombres");
            return View();
        }

        // POST: Logros/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")] // <--- CANDADO FUERTE
        public async Task<IActionResult> Create([Bind("IdLogro,TituloLogro,DescripcionLogro,PuntosOtorgados,FechaObtencion,IdUsuario")] Logro logro)
        {
            ModelState.Remove("IdUsuarioNavigation");

            if (ModelState.IsValid)
            {
                if (logro.FechaObtencion == null)
                {
                    logro.FechaObtencion = DateTime.Now;
                }

                if (logro.PuntosOtorgados == null)
                {
                    logro.PuntosOtorgados = 10;
                }
                _context.Add(logro);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["IdUsuario"] = new SelectList(_context.Usuario, "IdUsuario", "Nombres", logro.IdUsuario);
            return View(logro);
        }

        // GET: Logros/Edit/5
        [Authorize(Roles = "Admin")] // <--- Solo Admin edita medallas
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var logro = await _context.Logro.FindAsync(id);
            if (logro == null) return NotFound();

            ViewData["IdUsuario"] = new SelectList(_context.Usuario, "IdUsuario", "Nombres", logro.IdUsuario);
            return View(logro);
        }

        // POST: Logros/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, [Bind("IdLogro,TituloLogro,DescripcionLogro,PuntosOtorgados,FechaObtencion,IdUsuario")] Logro logro)
        {
            if (id != logro.IdLogro) return NotFound();
            ModelState.Remove("IdUsuarioNavigation");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(logro);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!LogroExists(logro.IdLogro)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["IdUsuario"] = new SelectList(_context.Usuario, "IdUsuario", "Nombres", logro.IdUsuario);
            return View(logro);
        }

        // GET: Logros/Delete/5
        [Authorize(Roles = "Admin")] // <--- Solo Admin borra
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var logro = await _context.Logro
                .Include(l => l.IdUsuarioNavigation)
                .FirstOrDefaultAsync(m => m.IdLogro == id);

            if (logro == null) return NotFound();

            return View(logro);
        }

        // POST: Logros/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var logro = await _context.Logro.FindAsync(id);
            if (logro != null)
            {
                _context.Logro.Remove(logro);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool LogroExists(int id)
        {
            return _context.Logro.Any(e => e.IdLogro == id);
        }

        private bool EsMioOSoyAdmin(int idDuenoRecurso)
        {
            if (User.IsInRole("Admin")) return true;
            var idLogueado = User.Claims.FirstOrDefault(c => c.Type == "IdUsuario")?.Value;
            return idLogueado != null && int.Parse(idLogueado) == idDuenoRecurso;
        }
    }
}
