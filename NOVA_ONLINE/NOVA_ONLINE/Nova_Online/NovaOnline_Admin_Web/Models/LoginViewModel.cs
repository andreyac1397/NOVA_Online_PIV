using System.ComponentModel.DataAnnotations;

namespace NovaOnline_Admin_Web.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Debe ingresar un usuario")]
        public string Usuario { get; set; }

        [Required(ErrorMessage = "Debe ingresar una contraseña")]
        public string Contrasena { get; set; }

        public string MensajeError { get; set; }
    }
}
