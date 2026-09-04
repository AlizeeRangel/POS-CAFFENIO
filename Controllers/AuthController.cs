using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using POS_CAFFENIO.Datos;
using POS_CAFFENIO.ViewModels;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using POS_CAFFENIO.Models;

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
                return RedirectForRole(User.FindFirstValue(ClaimTypes.Role));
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
                // La contraseña se comprueba con BCrypt; nunca se compara el hash como texto.
                var usuario = await _context.usuarios
                    .FirstOrDefaultAsync(u => u.Nombre == modelo.Nombre);

                var accesoPersonal = modelo.TipoAcceso == "Personal" &&
                    (usuario?.Rol == RolesSistema.Administrador || usuario?.Rol == "Admin" || usuario?.Rol == RolesSistema.Caja || usuario?.Rol == RolesSistema.Ventas);
                var accesoUsuario = modelo.TipoAcceso == "Usuario" && usuario?.Rol == RolesSistema.Usuario;
                var passwordValida = false;
                if (usuario != null)
                {
                    try { passwordValida = BCrypt.Net.BCrypt.Verify(modelo.Contrasena, usuario.Contrasena); }
                    catch { passwordValida = false; } // Cuenta antigua sin hash: se migra abajo al validar su contraseña.
                }

                if (usuario != null && !passwordValida && usuario.Contrasena == modelo.Contrasena)
                {
                    usuario.Contrasena = BCrypt.Net.BCrypt.HashPassword(modelo.Contrasena);
                    await _context.SaveChangesAsync();
                    passwordValida = true;
                }

                if (usuario != null && passwordValida && (accesoPersonal || accesoUsuario))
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
                    return RedirectForRole(usuario.Rol);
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

        private IActionResult RedirectForRole(string? rol) => rol switch
        {
            RolesSistema.Administrador or "Admin" => RedirectToAction("Index", "Home"),
            RolesSistema.Ventas => RedirectToAction("Index", "Productos"),
            _ => RedirectToAction("Index", "Ventas")
        };
    }
}
