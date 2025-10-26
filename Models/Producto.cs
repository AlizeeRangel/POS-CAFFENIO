namespace POS_CAFFENIO.Models
{
    public class Producto
    {
        public int ProductoId { get; set; }
        public string Nombre { get; set; }
        public decimal PrecioBase { get; set; }
        public int CategoriaId { get; set; }
        public bool Disponible { get; set; }

        // Propiedad de navegación 
        public Categoria Categoria { get; set; }

        // Propiedad de navegación para DetalleVenta
        public ICollection<DetalleVenta> DetallesVenta { get; set; } = new List<DetalleVenta>();

        // Propiedad de navegación para la relación N:M con Ingrediente.
        public ICollection<ProductoIngrediente> Receta { get; set; } = new List<ProductoIngrediente>();
    }
}