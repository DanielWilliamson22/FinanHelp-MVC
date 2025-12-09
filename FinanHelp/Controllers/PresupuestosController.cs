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
    public class PresupuestosController : Controller
    {
        private readonly FinanHelpContext _context;

        public PresupuestosController(FinanHelpContext context)
        {
            _context = context;
        }

        // GET: Presupuestos
        public async Task<IActionResult> Index()
        {
            var idUsuarioClaim = User.Claims.FirstOrDefault(c => c.Type == "IdUsuario")?.Value;
            IQueryable<Presupuesto> query = _context.Presupuesto
                .Include(p => p.IdCategoriaNavigation)
                .Include(p => p.IdUsuarioNavigation);

            if (!User.IsInRole("Admin") && idUsuarioClaim != null)
            {
                var idUsuario = int.Parse(idUsuarioClaim);
                query = query.Where(p => p.IdUsuario == idUsuario);
            }

            return View(await query.ToListAsync());
        }

        // GET: Presupuestos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var presupuesto = await _context.Presupuesto
                .Include(p => p.IdCategoriaNavigation)
                .Include(p => p.IdUsuarioNavigation)
                .FirstOrDefaultAsync(m => m.IdPresupuesto == id);

            if (presupuesto == null) return NotFound();

            // SEGURIDAD
            if (!EsMioOSoyAdmin(presupuesto.IdUsuario)) return Forbid();

            return View(presupuesto);
        }

        // GET: Presupuestos/Create
        public IActionResult Create()
        {
            var categoriasGasto = _context.Categoria.Where(c => c.TipoOperacion == "Gasto");
            // Mejorar la lista de Categorías (Mostrar nombre en vez de ID)
            ViewData["IdCategoria"] = new SelectList(categoriasGasto, "IdCategoria", "NombreCategoria");

            if (User.IsInRole("Admin"))
            {
                ViewData["IdUsuario"] = new SelectList(_context.Usuario, "IdUsuario", "Nombres");
            }
            return View();
        }

        // POST: Presupuestos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdPresupuesto,NombrePresupuesto,MontoLimite,MontoGastadoActual,FechaInicio,FechaFin,PorcentajeAlerta,IdCategoria,IdUsuario")] Presupuesto presupuesto)
        {
            ModelState.Remove("IdUsuario");
            ModelState.Remove("IdUsuarioNavigation");
            ModelState.Remove("IdCategoriaNavigation");
            ModelState.Remove("Alerta");

            if (presupuesto.FechaFin < presupuesto.FechaInicio)
            {
                ModelState.AddModelError("FechaFin", "La fecha final no puede ser anterior a la inicial.");
            }

            if (ModelState.IsValid)
            {
                // ASIGNACIÓN DE DUEÑO
                if (!User.IsInRole("Admin"))
                {
                    var idPropio = int.Parse(User.Claims.First(c => c.Type == "IdUsuario").Value);
                    presupuesto.IdUsuario = idPropio;
                }
                if (presupuesto.MontoGastadoActual == null) presupuesto.MontoGastadoActual = 0;
                _context.Add(presupuesto);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            var categoriasGasto = _context.Categoria.Where(c => c.TipoOperacion == "Gasto");
            ViewData["IdCategoria"] = new SelectList(categoriasGasto, "IdCategoria", "NombreCategoria", presupuesto.IdCategoria);

            if (User.IsInRole("Admin"))
            {
                ViewData["IdUsuario"] = new SelectList(_context.Usuario, "IdUsuario", "Nombres", presupuesto.IdUsuario);
            }
            return View(presupuesto);
        }

        // GET: Presupuestos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var presupuesto = await _context.Presupuesto.FindAsync(id);
            if (presupuesto == null) return NotFound();

            // SEGURIDAD
            if (!EsMioOSoyAdmin(presupuesto.IdUsuario)) return Forbid();

            ViewData["IdCategoria"] = new SelectList(_context.Categoria, "IdCategoria", "NombreCategoria", presupuesto.IdCategoria);

            if (User.IsInRole("Admin"))
            {
                ViewData["IdUsuario"] = new SelectList(_context.Usuario, "IdUsuario", "Nombres", presupuesto.IdUsuario);
            }
            return View(presupuesto);
        }

        // POST: Presupuestos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdPresupuesto,NombrePresupuesto,MontoLimite,MontoGastadoActual,FechaInicio,FechaFin,PorcentajeAlerta,IdCategoria,IdUsuario")] Presupuesto presupuesto)
        {
            if (id != presupuesto.IdPresupuesto) return NotFound();

            ModelState.Remove("IdUsuario");
            ModelState.Remove("IdUsuarioNavigation");
            ModelState.Remove("IdCategoriaNavigation");
            ModelState.Remove("Alerta");

            // Validar fechas lógicamente
            if (presupuesto.FechaFin < presupuesto.FechaInicio)
            {
                ModelState.AddModelError("FechaFin", "La fecha final no puede ser anterior a la inicial.");
            }

            // SEGURIDAD
            var original = await _context.Presupuesto.AsNoTracking().FirstOrDefaultAsync(p => p.IdPresupuesto == id);
            if (original == null) return NotFound();

            if (!EsMioOSoyAdmin(original.IdUsuario)) return Forbid();

            if (ModelState.IsValid)
            {
                try
                {
                    if (!User.IsInRole("Admin"))
                    {
                        // Cliente no cambia dueño
                        presupuesto.IdUsuario = original.IdUsuario;
                    }
                    _context.Update(presupuesto);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PresupuestoExists(presupuesto.IdPresupuesto)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["IdCategoria"] = new SelectList(_context.Categoria, "IdCategoria", "NombreCategoria", presupuesto.IdCategoria);

            if (User.IsInRole("Admin"))
            {
                ViewData["IdUsuario"] = new SelectList(_context.Usuario, "IdUsuario", "Nombres", presupuesto.IdUsuario);
            }
            return View(presupuesto);
        }

        // GET: Presupuestos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var presupuesto = await _context.Presupuesto
                .Include(p => p.IdCategoriaNavigation)
                .Include(p => p.IdUsuarioNavigation)
                .FirstOrDefaultAsync(m => m.IdPresupuesto == id);

            if (presupuesto == null) return NotFound();

            // SEGURIDAD
            if (!EsMioOSoyAdmin(presupuesto.IdUsuario)) return Forbid();

            return View(presupuesto);
        }

        // POST: Presupuestos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var presupuesto = await _context.Presupuesto.FindAsync(id);
            if (presupuesto != null)
            {
                if (!EsMioOSoyAdmin(presupuesto.IdUsuario)) return Forbid();

                _context.Presupuesto.Remove(presupuesto);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool PresupuestoExists(int id)
        {
            return _context.Presupuesto.Any(e => e.IdPresupuesto == id);
        }

        private bool EsMioOSoyAdmin(int idDuenoRecurso)
        {
            if (User.IsInRole("Admin")) return true;

            var idLogueado = User.Claims.FirstOrDefault(c => c.Type == "IdUsuario")?.Value;
            return idLogueado != null && int.Parse(idLogueado) == idDuenoRecurso;
        }
    }
}
