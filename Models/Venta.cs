namespace POS_CAFFENIO.Models
{
    public class Venta
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Total { get; set; }
        public string MetodoDePago { get; set; }
        public int UsuarioId { get; set; }
        public bool Anulada { get; set; } = false;

        // Propiedad de navegación 
        public Usuario Usuario { get; set; }

        public ICollection<DetalleVenta> DetallesVenta { get; set; } = new List<DetalleVenta>();
    }
}