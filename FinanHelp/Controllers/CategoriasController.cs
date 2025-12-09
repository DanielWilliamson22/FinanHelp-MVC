using FinanHelp.Data;
using FinanHelp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinanHelp.Controllers
{
    [Authorize] // Todos pueden entrar a ver
    public class CategoriasController : Controller
    {
        private readonly FinanHelpContext _context;

        public CategoriasController(FinanHelpContext context)
        {
            _context = context;
        }

        // GET: Categorias (Visible para todos, para saber qué opciones hay)
        public async Task<IActionResult> Index()
        {
            return View(await _context.Categoria.ToListAsync());
        }

        // GET: Categorias/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var categoria = await _context.Categoria
                .FirstOrDefaultAsync(m => m.IdCategoria == id);

            if (categoria == null) return NotFound();

            return View(categoria);
        }

        // ---------------------------------------------------------
        // ZONA ADMIN: Gestión Maestra de Categorías
        // ---------------------------------------------------------

        // GET: Categorias/Create
        [Authorize(Roles = "Admin")] // <--- Solo Admin define categorías
        public IActionResult Create()
        {
            return View();
        }

        // POST: Categorias/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([Bind("IdCategoria,NombreCategoria,TipoOperacion")] Categoria categoria)
        {
            if (ModelState.IsValid)
            {
                _context.Add(categoria);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(categoria);
        }

        // GET: Categorias/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var categoria = await _context.Categoria.FindAsync(id);
            if (categoria == null) return NotFound();
            return View(categoria);
        }

        // POST: Categorias/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, [Bind("IdCategoria,NombreCategoria,TipoOperacion")] Categoria categoria)
        {
            if (id != categoria.IdCategoria) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(categoria);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CategoriaExists(categoria.IdCategoria)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(categoria);
        }

        // GET: Categorias/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var categoria = await _context.Categoria
                .FirstOrDefaultAsync(m => m.IdCategoria == id);
            if (categoria == null) return NotFound();

            return View(categoria);
        }

        // POST: Categorias/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var categoria = await _context.Categoria.FindAsync(id);
            if (categoria != null)
            {
                try
                {
                    _context.Categoria.Remove(categoria);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateException)
                {
                    // Error de llave foránea (SQL)
                    TempData["Error"] = "No se puede eliminar esta categoría porque ya tiene movimientos asociados.";
                    return RedirectToAction(nameof(Index)); // O volver a la vista Delete
                }
            }
            return RedirectToAction(nameof(Index));
        }


        private bool CategoriaExists(int id)
        {
            return _context.Categoria.Any(e => e.IdCategoria == id);
        }
    }
}
