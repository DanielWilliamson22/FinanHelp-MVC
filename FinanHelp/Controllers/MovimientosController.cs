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
    public class MovimientosController : Controller
    {
        private readonly FinanHelpContext _context;

        public MovimientosController(FinanHelpContext context)
        {
            _context = context;
        }

        // GET: Movimientos
        public async Task<IActionResult> Index()
        {
            var idUsuarioClaim = User.Claims.FirstOrDefault(c => c.Type == "IdUsuario")?.Value;
            IQueryable<Movimiento> query = _context.Movimiento
                .Include(m => m.IdCategoriaNavigation)
                .Include(m => m.IdCuentaNavigation)
                .Include(m => m.IdUsuarioNavigation);

            if (!User.IsInRole("Admin") && idUsuarioClaim != null)
            {
                var idUsuario = int.Parse(idUsuarioClaim);
                query = query.Where(m => m.IdUsuario == idUsuario);
            }

            return View(await query.ToListAsync());
        }

        // GET: Movimientos/Details/5
        public async Task<IActionResult> Details(long? id)
        {
            if (id == null) return NotFound();

            var movimiento = await _context.Movimiento
                .Include(m => m.IdCategoriaNavigation)
                .Include(m => m.IdCuentaNavigation)
                .Include(m => m.IdUsuarioNavigation)
                .FirstOrDefaultAsync(m => m.IdMovimiento == id);

            if (movimiento == null) return NotFound();

            // SEGURIDAD
            if (!EsMioOSoyAdmin(movimiento.IdUsuario)) return Forbid();

            return View(movimiento);
        }

        // GET: Movimientos/Create
        public IActionResult Create()
        {
            // CATEGORÍAS: Todos ven todas (nombres bonitos)
            ViewData["IdCategoria"] = new SelectList(_context.Categoria, "IdCategoria", "NombreCategoria");

            if (User.IsInRole("Admin"))
            {
                // Admin ve todo
                ViewData["IdCuenta"] = new SelectList(_context.Cuenta, "IdCuenta", "NombrePersonalizado");
                ViewData["IdUsuario"] = new SelectList(_context.Usuario, "IdUsuario", "Nombres");
            }
            else
            {
                // CLIENTE: Solo ve SUS propias cuentas para elegir
                var idPropio = int.Parse(User.Claims.First(c => c.Type == "IdUsuario").Value);
                var misCuentas = _context.Cuenta.Where(c => c.IdUsuario == idPropio);

                ViewData["IdCuenta"] = new SelectList(misCuentas, "IdCuenta", "NombrePersonalizado");
                // No enviamos IdUsuario porque se asigna automático
            }
            return View();
        }

        // POST: Movimientos/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdMovimiento,Monto,FechaMovimiento,Descripcion,Beneficiario,IdCuenta,IdCategoria,IdUsuario")] Movimiento movimiento)
        {
            ModelState.Remove("IdUsuario");
            ModelState.Remove("IdCategoriaNavigation");
            ModelState.Remove("IdCuentaNavigation");
            ModelState.Remove("IdUsuarioNavigation");
            if (ModelState.IsValid)
            {
                // ASIGNACIÓN DE DUEÑO
                if (!User.IsInRole("Admin"))
                {
                    var idPropio = int.Parse(User.Claims.First(c => c.Type == "IdUsuario").Value);
                    movimiento.IdUsuario = idPropio;

                    // SEGURIDAD EXTRA: Verificar que la cuenta elegida sea realmente mía
                    var cuentaEsMia = await _context.Cuenta.AnyAsync(c => c.IdCuenta == movimiento.IdCuenta && c.IdUsuario == idPropio);
                    if (!cuentaEsMia) return Forbid();
                }
                // ---------------------------------------------------------
                // 2. LÓGICA DE SALDOS (NUEVO)
                // ---------------------------------------------------------

                // Traemos la cuenta afectada
                var cuenta = await _context.Cuenta.FindAsync(movimiento.IdCuenta);

                // Traemos la categoría para saber si sumamos o restamos
                var categoria = await _context.Categoria.FindAsync(movimiento.IdCategoria);

                if (cuenta != null && categoria != null)
                {
                    if (categoria.TipoOperacion == "Ingreso")
                    {
                        cuenta.SaldoActual += movimiento.Monto;
                    }
                    else if (categoria.TipoOperacion == "Gasto")
                    {
                        cuenta.SaldoActual -= movimiento.Monto;
                    }
                    // Inversión y Transferencia pueden requerir lógica compleja, 
                    // por ahora tratémoslos como gastos (salida de dinero de esa cuenta)
                    else
                    {
                        cuenta.SaldoActual -= movimiento.Monto;
                    }

                    _context.Update(cuenta); // Marcamos la cuenta para actualizar
                }

                _context.Add(movimiento);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            // Recargar listas si falló
            ViewData["IdCategoria"] = new SelectList(_context.Categoria, "IdCategoria", "NombreCategoria", movimiento.IdCategoria);

            if (User.IsInRole("Admin"))
            {
                ViewData["IdCuenta"] = new SelectList(_context.Cuenta, "IdCuenta", "NombrePersonalizado", movimiento.IdCuenta);
                ViewData["IdUsuario"] = new SelectList(_context.Usuario, "IdUsuario", "Nombres", movimiento.IdUsuario);
            }
            else
            {
                var idPropio = int.Parse(User.Claims.First(c => c.Type == "IdUsuario").Value);
                var misCuentas = _context.Cuenta.Where(c => c.IdUsuario == idPropio);
                ViewData["IdCuenta"] = new SelectList(misCuentas, "IdCuenta", "NombrePersonalizado", movimiento.IdCuenta);
            }

            return View(movimiento);
        }

        // GET: Movimientos/Edit/5
        public async Task<IActionResult> Edit(long? id)
        {
            if (id == null) return NotFound();

            var movimiento = await _context.Movimiento.FindAsync(id);
            if (movimiento == null) return NotFound();

            // SEGURIDAD
            if (!EsMioOSoyAdmin(movimiento.IdUsuario)) return Forbid();

            ViewData["IdCategoria"] = new SelectList(_context.Categoria, "IdCategoria", "NombreCategoria", movimiento.IdCategoria);

            if (User.IsInRole("Admin"))
            {
                ViewData["IdCuenta"] = new SelectList(_context.Cuenta, "IdCuenta", "NombrePersonalizado", movimiento.IdCuenta);
                ViewData["IdUsuario"] = new SelectList(_context.Usuario, "IdUsuario", "Nombres", movimiento.IdUsuario);
            }
            else
            {
                // Solo mis cuentas
                var misCuentas = _context.Cuenta.Where(c => c.IdUsuario == movimiento.IdUsuario);
                ViewData["IdCuenta"] = new SelectList(misCuentas, "IdCuenta", "NombrePersonalizado", movimiento.IdCuenta);
            }
            return View(movimiento);
        }

        // POST: Movimientos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(long id, [Bind("IdMovimiento,Monto,FechaMovimiento,Descripcion,Beneficiario,IdCuenta,IdCategoria,IdUsuario")] Movimiento movimiento)
        {
            if (id != movimiento.IdMovimiento) return NotFound();

            ModelState.Remove("IdUsuario");
            ModelState.Remove("IdCategoriaNavigation");
            ModelState.Remove("IdCuentaNavigation");
            ModelState.Remove("IdUsuarioNavigation");

            // Traemos el original SIN tracking para leer datos viejos
            var original = await _context.Movimiento
                .AsNoTracking()
                .Include(m => m.IdCategoriaNavigation) // Importante para saber si era Gasto o Ingreso
                .FirstOrDefaultAsync(m => m.IdMovimiento == id);

            if (original == null) return NotFound();

            if (!EsMioOSoyAdmin(original.IdUsuario)) return Forbid();

            if (ModelState.IsValid)
            {
                try
                {
                    if (!User.IsInRole("Admin"))
                    {
                        movimiento.IdUsuario = original.IdUsuario;
 
                    }

                    var cuenta = await _context.Cuenta.FindAsync(movimiento.IdCuenta);

                    // 1. Reversar el movimiento ORIGINAL (Deshacer lo que se hizo)
                    // Si antes restó, ahora suma; si antes sumó, ahora resta.
                    if (original.IdCategoriaNavigation.TipoOperacion == "Ingreso")
                        cuenta.SaldoActual -= original.Monto;
                    else // Gasto, Transferencia, etc.
                        cuenta.SaldoActual += original.Monto;

                    // 2. Aplicar el movimiento NUEVO
                    var nuevaCategoria = await _context.Categoria.FindAsync(movimiento.IdCategoria);
                    if (nuevaCategoria.TipoOperacion == "Ingreso")
                        cuenta.SaldoActual += movimiento.Monto;
                    else
                        cuenta.SaldoActual -= movimiento.Monto;

                    _context.Update(cuenta); // Actualizar cuenta
                    _context.Update(movimiento); // Actualizar movimiento
                    // -------------------------------------
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MovimientoExists(movimiento.IdMovimiento)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }

            // Recargar listas (igual que en Create/Edit GET)
            ViewData["IdCategoria"] = new SelectList(_context.Categoria, "IdCategoria", "NombreCategoria", movimiento.IdCategoria);
            // ... (Lógica de recarga de listas Admin/Cliente igual al GET) ...

            return View(movimiento);
        }

        // GET: Movimientos/Delete/5
        public async Task<IActionResult> Delete(long? id)
        {
            if (id == null) return NotFound();

            var movimiento = await _context.Movimiento
                .Include(m => m.IdCategoriaNavigation)
                .Include(m => m.IdCuentaNavigation)
                .Include(m => m.IdUsuarioNavigation)
                .FirstOrDefaultAsync(m => m.IdMovimiento == id);

            if (movimiento == null) return NotFound();

            if (!EsMioOSoyAdmin(movimiento.IdUsuario)) return Forbid();

            return View(movimiento);
        }

        // POST: Movimientos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(long id)
        {
            var movimiento = await _context.Movimiento
                .Include(m => m.IdCategoriaNavigation)
                .FirstOrDefaultAsync(m => m.IdMovimiento == id);


            if (movimiento != null)
            {
                if (!EsMioOSoyAdmin(movimiento.IdUsuario)) return Forbid();

                // ---------------------------------------------------------
                // REVERSAR SALDO
                // ---------------------------------------------------------
                var cuenta = await _context.Cuenta.FindAsync(movimiento.IdCuenta);
                if (cuenta != null)
                {
                    // Si era ingreso, lo restamos (porque se borró el ingreso)
                    if (movimiento.IdCategoriaNavigation.TipoOperacion == "Ingreso")
                    {
                        cuenta.SaldoActual -= movimiento.Monto;
                    }
                    // Si era gasto, lo sumamos (devolvemos la plata a la cuenta)
                    else
                    {
                        cuenta.SaldoActual += movimiento.Monto;
                    }
                    _context.Update(cuenta);
                }
                // ---------------------------------------------------------

                _context.Movimiento.Remove(movimiento);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool MovimientoExists(long id)
        {
            return _context.Movimiento.Any(e => e.IdMovimiento == id);
        }

        private bool EsMioOSoyAdmin(int idDuenoRecurso)
        {
            if (User.IsInRole("Admin")) return true;
            var idLogueado = User.Claims.FirstOrDefault(c => c.Type == "IdUsuario")?.Value;
            return idLogueado != null && int.Parse(idLogueado) == idDuenoRecurso;
        }
    }
}
