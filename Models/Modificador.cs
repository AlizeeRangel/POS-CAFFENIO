namespace POS_CAFFENIO.Models
{
    public class Modificador
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public decimal PrecioAdicional { get; set; }

        // Propiedad de navegación
        public ICollection<DetalleModificador> DetallesVentaModificadores { get; set; } = new List<DetalleModificador>();
    }
}