namespace POS_CAFFENIO.Models
{
    public class DetalleModificador
    {
        public int DetalleVentaId { get; set; }
        public int ModificadorId { get; set; }

        // Propiedades de navegación 
        public DetalleVenta DetalleVenta { get; set; }
        public Modificador Modificador { get; set; }
    }
}