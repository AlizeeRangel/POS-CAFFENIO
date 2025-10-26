namespace POS_CAFFENIO.Models
{
    public class ProductoIngrediente
    {
        public int ProductoId { get; set; }
        public int IngredienteId { get; set; }
        public decimal CantidadRequerida { get; set; } 

        // Propiedades de navegación 
        public Producto Producto { get; set; }
        public Ingrediente Ingrediente { get; set; }
    }
}