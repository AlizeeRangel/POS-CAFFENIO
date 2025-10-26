namespace POS_CAFFENIO.Models
{
    public class Categoria
    {
        public int CategoriaId { get; set; }
        public string Nombre { get; set; }

        // Propiedad de navegación (Colección)
        // Una categoría puede tener muchos productos.
        public ICollection<Producto> Productos { get; set; } = new List<Producto>();
    }
}