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
    public class MetasController : Controller
    {
        private readonly FinanHelpContext _context;

        public MetasController(FinanHelpContext context)
        {
            _context = context;
        }

        // GET: Metas
        public async Task<IActionResult> Index()
        {
            var idUsuarioClaim = User.Claims.FirstOrDefault(c => c.Type == "IdUsuario")?.Value;
            IQueryable<Meta> query = _context.Meta.Include(m => m.IdUsuarioNavigation);

            if (!User.IsInRole("Admin") && idUsuarioClaim != null)
            {
                var idUsuario = int.Parse(idUsuarioClaim);
                query = query.Where(m => m.IdUsuario == idUsuario);
            }

            return View(await query.ToListAsync());
        }

        // GET: Metas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var meta = await _context.Meta
                .Include(m => m.IdUsuarioNavigation)
                .FirstOrDefaultAsync(m => m.IdMeta == id);

            if (meta == null) return NotFound();

            // SEGURIDAD
            if (!EsMioOSoyAdmin(meta.IdUsuario)) return Forbid();

            return View(meta);
        }

        // GET: Metas/Create
        public IActionResult Create()
        {
            if (User.IsInRole("Admin"))
            {
                ViewData["IdUsuario"] = new SelectList(_context.Usuario, "IdUsuario", "Nombres");
            }
            // Clientes no necesitan ver el selector de usuario
            return View();
        }

        // POST: Metas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdMeta,NombreMeta,DescripcionMeta,MontoObjetivo,MontoAhorrado,FechaLimite,Prioridad,EstadoMeta,IdUsuario")] Meta meta)
        {
            ModelState.Remove("IdUsuario");
            ModelState.Remove("IdUsuarioNavigation");
            ModelState.Remove("Alerta");

            if (ModelState.IsValid)
            {
                // ASIGNACIÓN DE DUEÑO
                if (!User.IsInRole("Admin"))
                {
                    var idPropio = int.Parse(User.Claims.First(c => c.Type == "IdUsuario").Value);
                    meta.IdUsuario = idPropio;
                }
                if (meta.MontoAhorrado == null) meta.MontoAhorrado = 0;
                if (string.IsNullOrEmpty(meta.EstadoMeta)) meta.EstadoMeta = "En_Progreso";

                _context.Add(meta);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            if (User.IsInRole("Admin"))
            {
                ViewData["IdUsuario"] = new SelectList(_context.Usuario, "IdUsuario", "Nombres", meta.IdUsuario);
            }
            return View(meta);
        }

        // GET: Metas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var meta = await _context.Meta.FindAsync(id);
            if (meta == null) return NotFound();

            // SEGURIDAD
            if (!EsMioOSoyAdmin(meta.IdUsuario)) return Forbid();

            if (User.IsInRole("Admin"))
            {
                ViewData["IdUsuario"] = new SelectList(_context.Usuario, "IdUsuario", "Nombres", meta.IdUsuario);
            }
            return View(meta);
        }

        // POST: Metas/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdMeta,NombreMeta,DescripcionMeta,MontoObjetivo,MontoAhorrado,FechaLimite,Prioridad,EstadoMeta,IdUsuario")] Meta meta)
        {
            if (id != meta.IdMeta) return NotFound();

            ModelState.Remove("IdUsuario");
            ModelState.Remove("IdUsuarioNavigation");
            ModelState.Remove("Alerta");

            // SEGURIDAD
            var original = await _context.Meta.AsNoTracking().FirstOrDefaultAsync(m => m.IdMeta == id);
            if (original == null) return NotFound();

            if (!EsMioOSoyAdmin(original.IdUsuario)) return Forbid();

            if (ModelState.IsValid)
            {
                try
                {
                    if (!User.IsInRole("Admin"))
                    {
                        meta.IdUsuario = original.IdUsuario;
                    }
                    _context.Update(meta);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MetaExists(meta.IdMeta)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }

            if (User.IsInRole("Admin"))
            {
                ViewData["IdUsuario"] = new SelectList(_context.Usuario, "IdUsuario", "Nombres", meta.IdUsuario);
            }
            return View(meta);
        }

        // GET: Metas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var meta = await _context.Meta
                .Include(m => m.IdUsuarioNavigation)
                .FirstOrDefaultAsync(m => m.IdMeta == id);

            if (meta == null) return NotFound();

            // SEGURIDAD
            if (!EsMioOSoyAdmin(meta.IdUsuario)) return Forbid();

            return View(meta);
        }

        // POST: Metas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var meta = await _context.Meta.FindAsync(id);
            if (meta != null)
            {
                if (!EsMioOSoyAdmin(meta.IdUsuario)) return Forbid();

                _context.Meta.Remove(meta);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool MetaExists(int id)
        {
            return _context.Meta.Any(e => e.IdMeta == id);
        }

        private bool EsMioOSoyAdmin(int idDuenoRecurso)
        {
            if (User.IsInRole("Admin")) return true;
            var idLogueado = User.Claims.FirstOrDefault(c => c.Type == "IdUsuario")?.Value;
            return idLogueado != null && int.Parse(idLogueado) == idDuenoRecurso;
        }
    }
}
