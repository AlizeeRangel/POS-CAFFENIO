namespace POS_CAFFENIO.Models
{
    public class DetalleVenta
    {
        public int Id { get; set; }
        public int VentaId { get; set; }
        public int ProductoId { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal { get; set; }

        // Propiedades de navegación 
        public Venta Venta { get; set; }
        public Producto Producto { get; set; }

        // Propiedad de navegación para Modificadores aplicados al ítem.
        public ICollection<DetalleModificador> ModificadoresAplicados { get; set; } = new List<DetalleModificador>();
    }
}