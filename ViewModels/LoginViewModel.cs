using System.ComponentModel.DataAnnotations;

namespace POS_CAFFENIO.ViewModels
{
    // Este modelo se usa para capturar los datos del formulario de inicio de sesión.
    public class LoginViewModel
    {
        [Required(ErrorMessage = "El nombre de usuario es obligatorio.")]
        [Display(Name = "Usuario")]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña")]
        public string Contrasena { get; set; }

        [Required(ErrorMessage = "Selecciona el tipo de acceso.")]
        [Display(Name = "Ingresar como")]
        public string TipoAcceso { get; set; } = "Personal";
    }
}
