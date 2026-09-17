using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; 
using POS_CAFFENIO.Datos;
using POS_CAFFENIO.Models;
using POS_CAFFENIO.ViewModels; 
using System.Text.Json;


namespace POS_CAFFENIO.Controllers
{
    [Authorize(Roles = RolesSistema.PuedeVender)]
    public class VentasController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VentasController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var categoriasConProductos = await _context.categorias
                                                       .Include(c => c.Productos.Where(p => p.Disponible))
                                                       .ToListAsync();

            var viewModel = new VentaViewModel
            {
                CategoriasConProductos = categoriasConProductos,
                CarritoItems = new List<DetalleVenta>(),
                TotalVenta = 0.00m
            };

            return View(viewModel);
        }

        [HttpPost] 
        public IActionResult AgregarItem(int productoId)
        {
            var producto = _context.productos.FirstOrDefault(p => p.ProductoId == productoId);

            if (producto == null)
            {
                return NotFound();
            }

            List<DetalleVenta> carrito;
            string carritoJson = HttpContext.Session.GetString("CarritoPOS");

            if (string.IsNullOrEmpty(carritoJson))
            {
                carrito = new List<DetalleVenta>();
            }
            else
            {
                carrito = JsonSerializer.Deserialize<List<DetalleVenta>>(carritoJson);
            }

            var itemExistente = carrito.FirstOrDefault(d => d.ProductoId == productoId);

            if (itemExistente != null)
            {
                itemExistente.Cantidad++;
                itemExistente.Subtotal = itemExistente.Cantidad * itemExistente.PrecioUnitario;
            }
            else
            {
                carrito.Add(new DetalleVenta
                {
                    ProductoId = productoId,
                    Cantidad = 1,
                    PrecioUnitario = producto.PrecioBase,
                    Subtotal = producto.PrecioBase,
                    //Para agregar los modificadores se necesitará en una lógica más compleja
                });
            }

            // Guardar el carrito actualizado en la Sesión
            HttpContext.Session.SetString("CarritoPOS", JsonSerializer.Serialize(carrito));

            // Calcular el nuevo total
            decimal nuevoTotal = carrito.Sum(d => d.Subtotal);

            // Devolver una vista parcial actualizada para el frontend
            ViewBag.CarritoItems = carrito;
            ViewBag.TotalVenta = nuevoTotal;

            return PartialView("_CarritoPartial");
        }

        [HttpPost]
        public IActionResult RemoverItem(int productoId)
        {
            List<DetalleVenta> carrito;
            string carritoJson = HttpContext.Session.GetString("CarritoPOS");

            // Si el carrito esta vacío o no existe salimos
            if (string.IsNullOrEmpty(carritoJson))
            {
                // No hace nada si el carrito ya esta vacío
                ViewBag.CarritoItems = new List<DetalleVenta>();
                ViewBag.TotalVenta = 0.00m;
                return PartialView("_CarritoPartial");
            }

            carrito = JsonSerializer.Deserialize<List<DetalleVenta>>(carritoJson);

            // Busca el ítem a remover
            var itemExistente = carrito.FirstOrDefault(d => d.ProductoId == productoId);

            if (itemExistente != null)
            {
                if (itemExistente.Cantidad > 1)
                {
                    // Disminuir la cantidad
                    itemExistente.Cantidad--;
                    itemExistente.Subtotal = itemExistente.Cantidad * itemExistente.PrecioUnitario;
                }
                else
                {
                    // Si la cantidad es 1, remover completamente el ítem de la lista
                    carrito.Remove(itemExistente);
                }
            }

            // Serializar y guardar el carrito actualizado en la Sesión
            HttpContext.Session.SetString("CarritoPOS", JsonSerializer.Serialize(carrito));

            // Calcular el nuevo total
            decimal nuevoTotal = carrito.Sum(d => d.Subtotal);

            // Devolver la vista parcial actualizada
            ViewBag.CarritoItems = carrito;
            ViewBag.TotalVenta = nuevoTotal;

            return PartialView("_CarritoPartial");
        }

        [HttpPost]
        public async Task<IActionResult> ProcesarVenta(string metodoPago) // <--- ¡AQUÍ ESTÁ EL CAMBIO! Ahora acepta el parámetro.
        {
            // Deserializar el carrito de la Sesión
            List<DetalleVenta> detalles;
            string carritoJson = HttpContext.Session.GetString("CarritoPOS");

            if (string.IsNullOrEmpty(carritoJson))
            {
                // No procesa nada si el carrito esta vacío
                return Json(new { success = false, message = "El carrito está vacío." });
            }

            try
            {
                detalles = System.Text.Json.JsonSerializer.Deserialize<List<DetalleVenta>>(carritoJson);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error de deserialización: {ex.Message}");
                return Json(new { success = false, message = "Error interno al procesar el carrito." });
            }

            if (detalles == null || detalles.Count == 0)
            {
                return Json(new { success = false, message = "El carrito está vacío." });
            }

            // Crear el encabezado de la Venta
            var nuevaVenta = new Venta
            {
                Fecha = DateTime.Now,
                Total = detalles.Sum(d => d.Subtotal),

                // Los clientes pueden comprar sin tener una cuenta; en ese caso la venta no se asocia a un empleado.
                UsuarioId = int.TryParse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value, out var usuarioId)
                    ? usuarioId
                    : null,
                // CAMBIO CRÍTICO: Asignar el método de pago recibido en lugar de "Efectivo" fijo.
                MetodoDePago = metodoPago ?? "Efectivo",
            };

            // Iniciar la transacción y guardar la Venta
            _context.ventas.Add(nuevaVenta);
            await _context.SaveChangesAsync(); // Guarda la cabecera para obtener el Id

            // Asignar el ID de la Venta a cada detalle y guardarlos
            foreach (var detalle in detalles)
            {
                detalle.VentaId = nuevaVenta.Id;
            }

            _context.detalleVentas.AddRange(detalles);
            await _context.SaveChangesAsync();

            // Limpiar la Sesión del Carrito
            HttpContext.Session.Remove("CarritoPOS");

            // Devolver una respuesta JSON con la URL de redirección
            return Json(new
            {
                success = true,
                // Genera la URL para la nueva acción 'VerTicket' con el ID de la venta
                redirectUrl = Url.Action("VerTicket", new { id = nuevaVenta.Id })
            });
        }

        [HttpPost]
        public IActionResult LimpiarCarrito()
        {
            // Elimina la clave del carrito de la sesión
            HttpContext.Session.Remove("CarritoPOS");

            // Devuelve un resultado vacío (Json o Content) para notificar al AJAX que funcionó
            return Json(new { success = true });
        }

        public async Task<IActionResult> VerTicket(int id)
        {
            if (id == 0)
            {
                return NotFound();
            }

            // Busca la Venta e incluye su Usuario y sus DetallesVenta
            var venta = await _context.ventas
                .Include(v => v.Usuario)         // Para ver quién la cobró
                .Include(v => v.DetallesVenta)
                    .ThenInclude(dv => dv.Producto) // Para ver el nombre del producto en el detalle
                .FirstOrDefaultAsync(v => v.Id == id);

            if (venta == null)
            {
                return NotFound();
            }

            // Usaremos el modelo Venta como ViewModel para la vista
            return View(venta);
        }
    }
}
