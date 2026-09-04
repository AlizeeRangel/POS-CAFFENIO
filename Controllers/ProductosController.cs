using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using POS_CAFFENIO.Datos;
using POS_CAFFENIO.Models;

namespace POS_CAFFENIO.Controllers
{
    [Authorize(Roles = RolesSistema.PuedeGestionarProductos)]
    public class ProductosController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public ProductosController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public async Task<IActionResult> Index()
        {
            var productos = await _context.productos
                                          .Include(p => p.Categoria)
                                          .ToListAsync();

            return View(productos);
        }

        public async Task<IActionResult> Crear()
        {
            ViewBag.CategoriaId = await _context.categorias.ToListAsync();

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken] 
        public async Task<IActionResult> Crear(Producto producto, IFormFile? imagen)
        {
            ModelState.Remove("Categoria");
            ModelState.Remove("Receta");
            ModelState.Remove("DetallesVenta");

            if (ModelState.IsValid)
            {
                producto.ImagenUrl = await GuardarImagen(imagen);
                if (!ModelState.IsValid)
                {
                    ViewBag.CategoriaId = await _context.categorias.ToListAsync();
                    return View(producto);
                }
                _context.Add(producto);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.CategoriaId = await _context.categorias.ToListAsync();
            return View(producto);
        }

        public async Task<IActionResult> Editar(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var producto = await _context.productos.FindAsync(id);

            if (producto == null)
            {
                return NotFound();
            }

            ViewBag.CategoriaId = await _context.categorias.ToListAsync();

            return View(producto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, Producto producto, IFormFile? imagen)
        {
            if (id != producto.ProductoId) 
            {
                return NotFound();
            }

            ModelState.Remove("Categoria");
            ModelState.Remove("Receta");
            ModelState.Remove("DetallesVenta");

            if (ModelState.IsValid)
            {
                try
                {
                    var existente = await _context.productos.FindAsync(id);
                    if (existente == null) return NotFound();
                    existente.Nombre = producto.Nombre;
                    existente.PrecioBase = producto.PrecioBase;
                    existente.CategoriaId = producto.CategoriaId;
                    existente.Disponible = producto.Disponible;
                    var nuevaImagen = await GuardarImagen(imagen);
                    if (!ModelState.IsValid)
                    {
                        ViewBag.CategoriaId = await _context.categorias.ToListAsync();
                        return View(producto);
                    }
                    if (nuevaImagen != null) existente.ImagenUrl = nuevaImagen;
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.productos.Any(e => e.ProductoId == producto.ProductoId))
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

            ViewBag.CategoriaId = await _context.categorias.ToListAsync();
            return View(producto);
        }

        private async Task<string?> GuardarImagen(IFormFile? imagen)
        {
            if (imagen == null || imagen.Length == 0) return null;
            if (!imagen.ContentType.StartsWith("image/")) { ModelState.AddModelError("imagen", "El archivo debe ser una imagen."); return null; }
            if (imagen.Length > 5 * 1024 * 1024) { ModelState.AddModelError("imagen", "La imagen no puede superar 5 MB."); return null; }
            var extension = Path.GetExtension(imagen.FileName).ToLowerInvariant();
            var permitidas = new[] { ".jpg", ".jpeg", ".png", ".webp", ".gif" };
            if (!permitidas.Contains(extension)) { ModelState.AddModelError("imagen", "Formato de imagen no permitido."); return null; }
            var carpeta = Path.Combine(_environment.WebRootPath, "images", "productos");
            Directory.CreateDirectory(carpeta);
            var archivo = $"{Guid.NewGuid():N}{extension}";
            await using var stream = System.IO.File.Create(Path.Combine(carpeta, archivo));
            await imagen.CopyToAsync(stream);
            return $"/images/productos/{archivo}";
        }

        public async Task<IActionResult> Eliminar(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var producto = await _context.productos
                .Include(p => p.Categoria) 
                .FirstOrDefaultAsync(m => m.ProductoId == id);

            if (producto == null)
            {
                return NotFound();
            }

            return View(producto);
        }

        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarEliminar(int id)
        {
            var producto = await _context.productos.FindAsync(id);

            if (producto != null)
            {
                _context.productos.Remove(producto);

                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
