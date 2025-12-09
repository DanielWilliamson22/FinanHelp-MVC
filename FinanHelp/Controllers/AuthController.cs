using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FinanHelp.Data;
using FinanHelp.Models;

namespace FinanHelp.Controllers
{
    public class AuthController : Controller
    {
        private readonly FinanHelpContext _context;

        public AuthController(FinanHelpContext context)
        {
            _context = context;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string correo, string clave)
        {
            // Buscamos usuario por correo y clave
            var usuario = await _context.Usuario
                .FirstOrDefaultAsync(u => u.Correo == correo && u.Clave == clave);

            if (usuario == null)
            {
                // Usamos TempData para mostrar el error en el Modal
                TempData["LoginError"] = "Usuario o clave incorrectos";
                return RedirectToAction("Index", "Home");
            }

            // Crear la identidad del usuario (Claims)
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, usuario.Nombres), // Ojo: En tu BD nueva es NombreUsuario
                new Claim("IdUsuario", usuario.IdUsuario.ToString()),
                new Claim(ClaimTypes.Role, usuario.Rol ?? "Cliente")
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            // Iniciar Sesión (Crear Cookie)
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

            // Redirigir según el rol (Opcional, o directo a Usuarios)
            return RedirectToAction("Index", "Usuarios");
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }
    }
}


