using POS_CAFFENIO.Models;

namespace POS_CAFFENIO.ViewModels
{
    public class VentaViewModel
    {
        // Lista de categorías con sus productos asociados (para el menú principal)
        public List<Categoria> CategoriasConProductos { get; set; } = new List<Categoria>();

        // Lista de ítems temporales en el carrito
        public List<DetalleVenta> CarritoItems { get; set; } = new List<DetalleVenta>();

        public decimal TotalVenta { get; set; }
    }
}