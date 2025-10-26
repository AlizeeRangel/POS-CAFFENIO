namespace POS_CAFFENIO.Models
{
    public class Ingrediente
    {
        public int IngredienteId { get; set; }
        public string Nombre { get; set; }
        public string UnidadMedida { get; set; }
        public int Stock_Actual { get; set; }

        // Propiedad de navegación para la relación N:M con Producto.
        public ICollection<ProductoIngrediente> ProductosReceta { get; set; } = new List<ProductoIngrediente>();
    }
}