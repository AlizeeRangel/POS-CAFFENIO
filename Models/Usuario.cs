using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace POS_CAFFENIO.Models
{
    public class Usuario
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Nombre { get; set; }

        
        [Required]
        [DataType(DataType.Password)] // Sugiere que el input es un campo de contraseña
        public string Contrasena { get; set; }

        [Required]
        [StringLength(50)]
        public string Rol { get; set; } 

        // Propiedad de navegación (relación 1:N con Venta)
        public ICollection<Venta>? Ventas { get; set; }
    }
}