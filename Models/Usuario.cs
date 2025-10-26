using Microsoft.AspNetCore.Identity;

namespace POS_CAFFENIO.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Rol { get; set; }

        // Propiedad de navegación 
        public ICollection<Venta> Ventas { get; set; } = new List<Venta>();
    }
}