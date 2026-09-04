using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using POS_CAFFENIO.Datos;
using POS_CAFFENIO.Models;

namespace POS_CAFFENIO.Controllers
{
    [Authorize(Roles = RolesSistema.Administrador + ",Admin")]
    public class UsuariosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UsuariosController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var usuarios = await _context.usuarios.ToListAsync();
            return View(usuarios);
        }

        public IActionResult Crear()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(Usuario usuario)
        {
            if (!EsRolValido(usuario.Rol)) ModelState.AddModelError("Rol", "Selecciona un rol válido.");
            if (ModelState.IsValid)
            {
                usuario.Contrasena = BCrypt.Net.BCrypt.HashPassword(usuario.Contrasena);
                _context.Add(usuario);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(usuario);
        }

        public async Task<IActionResult> Editar(int? id)
        {
            if (id == null) return NotFound();

            var usuario = await _context.usuarios.FindAsync(id);

            if (usuario == null) return NotFound();

            return View(usuario);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, Usuario usuario)
        {
            if (id != usuario.Id)
            {
                return NotFound();
            }

            ModelState.Remove("Contrasena");
            if (!EsRolValido(usuario.Rol)) ModelState.AddModelError("Rol", "Selecciona un rol válido.");

            if (ModelState.IsValid)
            {
                try
                {
                    var usuarioExistente = await _context.usuarios.FindAsync(id);
                    if (usuarioExistente == null)
                    {
                        return NotFound();
                    }

                    usuarioExistente.Nombre = usuario.Nombre;
                    usuarioExistente.Rol = usuario.Rol;

                    if (!string.IsNullOrWhiteSpace(usuario.Contrasena))
                    {
                        usuarioExistente.Contrasena = BCrypt.Net.BCrypt.HashPassword(usuario.Contrasena);
                    }
                    _context.Update(usuarioExistente);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.usuarios.Any(e => e.Id == usuario.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(usuario);
        }

        private static bool EsRolValido(string? rol) => rol is RolesSistema.Administrador or RolesSistema.Caja or RolesSistema.Ventas or RolesSistema.Usuario;

        public async Task<IActionResult> Eliminar(int? id)
        {
            if (id == null) return NotFound();

            var usuario = await _context.usuarios.FirstOrDefaultAsync(m => m.Id == id);

            if (usuario == null) return NotFound();

            return View(usuario);
        }

        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarEliminar(int id)
        {
            var usuario = await _context.usuarios.FindAsync(id);

            if (usuario != null)
            {
                _context.usuarios.Remove(usuario);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
