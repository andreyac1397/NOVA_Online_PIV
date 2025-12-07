using System.ComponentModel.DataAnnotations;

namespace WebNovaOnline.Models.Usuarios
{
    public class UsuarioModificarModel
    {
        [Required]
        public string Identificacion { get; set; }

        [Required]
        public string Nombre { get; set; }

        [Required]
        public string PrimerApellido { get; set; }

        public string SegundoApellido { get; set; }

        [Required]
        [EmailAddress]
        public string Correo { get; set; }


        [Required]
        public int Tipo { get; set; }

        // 🔥 ESTA PROPIEDAD FALTABA
        [Required]
        public string Estado { get; set; }
    }
}
