using System.ComponentModel.DataAnnotations;

namespace WebNovaOnline.Models.Usuarios
{
    public class UsuarioCrearModel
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
        public string Usuario { get; set; }

        [Required]
        public int Tipo { get; set; } // 1 = Admin, 2 = Cliente
    }
}
