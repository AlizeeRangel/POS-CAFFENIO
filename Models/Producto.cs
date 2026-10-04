using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Collections.Generic;

namespace POS_CAFFENIO.Models
{
    public class Producto
    {
        public int ProductoId { get; set; } // Tu PK original

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100)]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "El precio base es obligatorio")]
        [Display(Name = "Precio Base")]
        [Column(TypeName = "decimal(10, 2)")]
        [Range(0.01, 99999999.99, ErrorMessage = "El precio debe ser mayor que cero")]
        public decimal PrecioBase { get; set; }

        [Required(ErrorMessage = "La disponibilidad es obligatoria")]
        public bool Disponible { get; set; } // Retenemos tu campo de disponibilidad

        [StringLength(260)]
        public string? ImagenUrl { get; set; }

        [Required(ErrorMessage = "La categoría es obligatoria")]
        public int CategoriaId { get; set; }

        // Propiedad de navegación
        public Categoria? Categoria { get; set; }

        // Propiedad de navegación para DetalleVenta
        public ICollection<DetalleVenta> DetallesVenta { get; set; } = new List<DetalleVenta>();

        // Propiedad de navegación para la relación N:M con Ingrediente (tu relación original)
        public ICollection<ProductoIngrediente> Receta { get; set; } = new List<ProductoIngrediente>();
    }
}
