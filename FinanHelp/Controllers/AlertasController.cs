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
    public class AlertasController : Controller
    {
        private readonly FinanHelpContext _context;

        public AlertasController(FinanHelpContext context)
        {
            _context = context;
        }

        // GET: Alertas
        public async Task<IActionResult> Index()
        {
            var idUsuarioClaim = User.Claims.FirstOrDefault(c => c.Type == "IdUsuario")?.Value;
            IQueryable<Alerta> query = _context.Alerta
                .Include(a => a.IdDeudaNavigation)
                .Include(a => a.IdMetaNavigation)
                .Include(a => a.IdPresupuestoNavigation)
                .Include(a => a.IdUsuarioNavigation);

            if (!User.IsInRole("Admin") && idUsuarioClaim != null)
            {
                var idUsuario = int.Parse(idUsuarioClaim);
                query = query.Where(a => a.IdUsuario == idUsuario);
            }

            return View(await query.ToListAsync());
        }

        // GET: Alertas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var alerta = await _context.Alerta
                .Include(a => a.IdDeudaNavigation)
                .Include(a => a.IdMetaNavigation)
                .Include(a => a.IdPresupuestoNavigation)
                .Include(a => a.IdUsuarioNavigation)
                .FirstOrDefaultAsync(m => m.IdAlerta == id);

            if (alerta == null) return NotFound();

            // SEGURIDAD
            if (!EsMioOSoyAdmin(alerta.IdUsuario)) return Forbid();

            // LÓGICA DE NEGOCIO: Si la veo, la marco como leída automáticamente
            if (!alerta.Leido)
            {
                alerta.Leido = true;
                _context.Update(alerta);
                await _context.SaveChangesAsync();
            }

            return View(alerta);
        }

        // ---------------------------------------------------------
        // ZONA ADMIN: Crear alertas manuales (El sistema crea las automáticas)
        // ---------------------------------------------------------

        // GET: Alertas/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            ViewData["IdDeuda"] = new SelectList(_context.Deuda, "IdDeuda", "NombreDeuda");
            ViewData["IdMeta"] = new SelectList(_context.Meta, "IdMeta", "NombreMeta");
            ViewData["IdPresupuesto"] = new SelectList(_context.Presupuesto, "IdPresupuesto", "NombrePresupuesto");
            ViewData["IdUsuario"] = new SelectList(_context.Usuario, "IdUsuario", "Nombres");
            return View();
        }

        // POST: Alertas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([Bind("IdAlerta,TituloAlerta,MensajeAlerta,FechaCreacion,Leido,TipoAlerta,IdUsuario,IdMeta,IdPresupuesto,IdDeuda")] Alerta alerta)
        {
            ModelState.Remove("IdUsuarioNavigation");
            ModelState.Remove("IdMetaNavigation");
            ModelState.Remove("IdPresupuestoNavigation");
            ModelState.Remove("IdDeudaNavigation");

            if (ModelState.IsValid)
            {
                alerta.FechaCreacion = DateTime.Now;
                alerta.Leido = false;
                if (string.IsNullOrEmpty(alerta.TipoAlerta)) alerta.TipoAlerta = "Informativa";
                _context.Add(alerta);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            // Recargar listas
            ViewData["IdDeuda"] = new SelectList(_context.Deuda, "IdDeuda", "NombreDeuda", alerta.IdDeuda);
            ViewData["IdMeta"] = new SelectList(_context.Meta, "IdMeta", "NombreMeta", alerta.IdMeta);
            ViewData["IdPresupuesto"] = new SelectList(_context.Presupuesto, "IdPresupuesto", "NombrePresupuesto", alerta.IdPresupuesto);
            ViewData["IdUsuario"] = new SelectList(_context.Usuario, "IdUsuario", "Nombres", alerta.IdUsuario);
            return View(alerta);
        }

        // GET: Alertas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var alerta = await _context.Alerta.FindAsync(id);
            if (alerta == null) return NotFound();

            // SEGURIDAD
            if (!EsMioOSoyAdmin(alerta.IdUsuario)) return Forbid();

            // Si es Cliente, marca leído y sale (Lógica rápida)
            if (!User.IsInRole("Admin"))
            {
                alerta.Leido = true;
                _context.Update(alerta);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // --- CARGA DE LISTAS BLINDADA CONTRA NULOS ---
            // Restauramos la lógica original pero segura (usando .Nombre para todo)

            var listaDeudas = await _context.Deuda
                 .Select(d => new { d.IdDeuda, Nombre = d.NombreDeuda ?? "Sin Nombre" })
                 .ToListAsync();

            var listaMetas = await _context.Meta
                .Select(m => new { m.IdMeta, Nombre = m.NombreMeta ?? "Sin Nombre" })
                .ToListAsync();

            var listaPresupuestos = await _context.Presupuesto
                .Select(p => new { p.IdPresupuesto, Nombre = p.NombrePresupuesto ?? "Sin Nombre" })
                .ToListAsync();

            var listaUsuarios = await _context.Usuario
                .Select(u => new { u.IdUsuario, Nombre = u.Nombres ?? "Sin Nombre" })
                .ToListAsync();

            // Usamos "Nombre" como text field para todos
            ViewData["IdDeuda"] = new SelectList(listaDeudas, "IdDeuda", "Nombre", alerta.IdDeuda);
            ViewData["IdMeta"] = new SelectList(listaMetas, "IdMeta", "Nombre", alerta.IdMeta);
            ViewData["IdPresupuesto"] = new SelectList(listaPresupuestos, "IdPresupuesto", "Nombre", alerta.IdPresupuesto);
            ViewData["IdUsuario"] = new SelectList(listaUsuarios, "IdUsuario", "Nombre", alerta.IdUsuario);

            return View(alerta);
        }

        // POST: Alertas/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")] // Solo Admin edita contenido
        public async Task<IActionResult> Edit(int id, [Bind("IdAlerta,TituloAlerta,MensajeAlerta,FechaCreacion,Leido,TipoAlerta,IdUsuario,IdMeta,IdPresupuesto,IdDeuda")] Alerta alerta)
        {
            if (id != alerta.IdAlerta) return NotFound();

            // Limpiamos validaciones de navegación
            ModelState.Remove("IdUsuarioNavigation");
            ModelState.Remove("IdMetaNavigation");
            ModelState.Remove("IdPresupuestoNavigation");
            ModelState.Remove("IdDeudaNavigation");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(alerta);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AlertaExists(alerta.IdAlerta)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }

            // --- RECARGA DE LISTAS SI FALLA LA VALIDACIÓN ---
            // Repetimos la lógica blindada del GET para que no explote si vuelve a la vista

            var listaDeudas = await _context.Deuda
                 .Select(d => new { d.IdDeuda, Nombre = d.NombreDeuda ?? "Sin Nombre" })
                 .ToListAsync();

            var listaMetas = await _context.Meta
                .Select(m => new { m.IdMeta, Nombre = m.NombreMeta ?? "Sin Nombre" })
                .ToListAsync();

            var listaPresupuestos = await _context.Presupuesto
                .Select(p => new { p.IdPresupuesto, Nombre = p.NombrePresupuesto ?? "Sin Nombre" })
                .ToListAsync();

            var listaUsuarios = await _context.Usuario
                .Select(u => new { u.IdUsuario, Nombre = u.Nombres ?? "Sin Nombre" })
                .ToListAsync();

            ViewData["IdDeuda"] = new SelectList(listaDeudas, "IdDeuda", "Nombre", alerta.IdDeuda);
            ViewData["IdMeta"] = new SelectList(listaMetas, "IdMeta", "Nombre", alerta.IdMeta);
            ViewData["IdPresupuesto"] = new SelectList(listaPresupuestos, "IdPresupuesto", "Nombre", alerta.IdPresupuesto);
            ViewData["IdUsuario"] = new SelectList(listaUsuarios, "IdUsuario", "Nombre", alerta.IdUsuario);

            return View(alerta);
        }


        // GET: Alertas/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var alerta = await _context.Alerta
                .Include(a => a.IdDeudaNavigation)
                .Include(a => a.IdMetaNavigation)
                .Include(a => a.IdPresupuestoNavigation)
                .Include(a => a.IdUsuarioNavigation)
                .FirstOrDefaultAsync(m => m.IdAlerta == id);

            if (alerta == null) return NotFound();

            return View(alerta);
        }

        // POST: Alertas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var alerta = await _context.Alerta.FindAsync(id);
            if (alerta != null)
            {
                _context.Alerta.Remove(alerta);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool AlertaExists(int id)
        {
            return _context.Alerta.Any(e => e.IdAlerta == id);
        }

        private bool EsMioOSoyAdmin(int idDuenoRecurso)
        {
            if (User.IsInRole("Admin")) return true;
            var idLogueado = User.Claims.FirstOrDefault(c => c.Type == "IdUsuario")?.Value;
            return idLogueado != null && int.Parse(idLogueado) == idDuenoRecurso;
        }
    }
}
