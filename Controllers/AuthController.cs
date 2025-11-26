using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using POS_CAFFENIO.Datos;
using POS_CAFFENIO.ViewModels;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;

namespace POS_CAFFENIO.Controllers
{
    public class AuthController : Controller
    {
        private readonly ApplicationDbContext _context;
        // Definimos la constante del esquema de autenticación que usamos en Program.cs
        private const string AuthScheme = "CookieAuth";

        public AuthController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Auth/Login - Muestra el formulario de inicio de sesión.
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Ventas");
            }
            return View();
        }

        // POST: /Auth/Login - Procesa el formulario y establece la sesión.
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel modelo)
        {
            if (ModelState.IsValid)
            {
                // Buscamos el usuario por Nombre y Contrasena.
                // NOTA: Recuerda que en un sistema real, Contrasena debe ser hasheada.
                var usuario = await _context.usuarios
                    .FirstOrDefaultAsync(u => u.Nombre == modelo.Nombre && u.Contrasena == modelo.Contrasena);

                if (usuario != null)
                {
                    // 1. Definimos la identidad del usuario a través de Claims.
                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
                        new Claim(ClaimTypes.Name, usuario.Nombre),
                        new Claim(ClaimTypes.Role, usuario.Rol),
                    };

                    // CREACIÓN DE LA IDENTIDAD: Usamos la constante por defecto para el tipo de autenticación.
                    var claimsIdentity = new ClaimsIdentity(
                        claims, CookieAuthenticationDefaults.AuthenticationScheme);

                    var authProperties = new AuthenticationProperties
                    {
                        IsPersistent = true,
                    };

                    // 2. INICIO DE SESIÓN: Aquí ESPECIFICAMOS nuestro esquema "CookieAuth"
                    // Esto resuelve el error "No sign-in authentication handler is registered for the scheme 'Cookies'".
                    await HttpContext.SignInAsync(
                        AuthScheme, // Usamos nuestra constante "CookieAuth"
                        new ClaimsPrincipal(claimsIdentity),
                        authProperties);

                    // Redirige al POS.
                    return RedirectToAction("Index", "Ventas");
                }

                // Error si las credenciales fallan.
                ModelState.AddModelError(string.Empty, "Credenciales inválidas. Usuario o contraseña incorrectos.");
            }

            return View(modelo);
        }

        // POST: /Auth/Logout - Cierra la sesión activa.
        [HttpPost]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            // Cierre de sesión, usamos nuestro esquema AuthScheme
            await HttpContext.SignOutAsync(AuthScheme);
            return RedirectToAction("Login", "Auth");
        }

        [HttpGet]
        public IActionResult AccesoDenegado()
        {
            return View();
        }
    }
}