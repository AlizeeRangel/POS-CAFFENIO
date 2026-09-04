using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using POS_CAFFENIO.Datos;
using POS_CAFFENIO.Models;

namespace POS_CAFFENIO.Controllers
{
    [Authorize(Roles = RolesSistema.Administrador + ",Admin")]
    public class ReportesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReportesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var ventas = await _context.ventas
                                       .Include(v => v.Usuario) 
                                       .OrderByDescending(v => v.Fecha)
                                       .ToListAsync();

            return View(ventas);
        }

        public async Task<IActionResult> VerDetalleVenta(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            // Se carga la Venta, incluyendo sus detalles de venta, el producto de cada detalle
            // y el usuario (cajero) que realizó la venta, para poder mostrar el ticket completo.
            var venta = await _context.ventas
                .Include(v => v.Usuario)
                .Include(v => v.DetallesVenta)
                    .ThenInclude(d => d.Producto)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (venta == null)
            {
                return NotFound();
            }

            return View(venta);
        }

        public async Task<IActionResult> AnularVenta(int? id)
        {
            if (id == null) return NotFound();

            var venta = await _context.ventas
                                      .Include(v => v.Usuario)
                                      .FirstOrDefaultAsync(m => m.Id == id);

            if (venta == null) return NotFound();

            if (venta.Anulada) 
            {
                TempData["Error"] = $"La venta #{id} ya ha sido anulada anteriormente.";
                return RedirectToAction(nameof(Index));
            }

            return View(venta); 
        }

        [HttpPost, ActionName("AnularVenta")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarAnulacion(int id)
        {
            var venta = await _context.ventas.FindAsync(id);

            if (venta != null)
            {
                if (!venta.Anulada)
                {
                    venta.Anulada = true;

                    _context.Update(venta);
                    await _context.SaveChangesAsync();

                    // Aquí ira la lógica para devolver el inventario cuando lo estemos usando.

                    TempData["Mensaje"] = $"La venta #{id} ha sido ANULADA exitosamente.";
                }
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
