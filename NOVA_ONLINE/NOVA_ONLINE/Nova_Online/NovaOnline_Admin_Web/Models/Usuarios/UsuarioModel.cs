namespace WebNovaOnline.Models.Usuarios
{
    public class UsuarioModel
    {
        public string Identificacion { get; set; }
        public string NombreCompleto { get; set; }
        public string Correo { get; set; }
        public string Estado { get; set; }

        public int Tipo { get; set; }
        public string TipoDescripcion { get; set; }
    }
}
