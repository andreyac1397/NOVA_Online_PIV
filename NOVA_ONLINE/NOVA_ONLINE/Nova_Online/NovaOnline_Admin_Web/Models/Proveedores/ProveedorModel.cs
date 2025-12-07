namespace WebNovaOnline.Models.Proveedores
{
    public class ProveedorModel
    {
        public string CedulaJuridica { get; set; }
        public string NombreEmpresa { get; set; }
        public string NombreContacto { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }
        public string Estado { get; set; } // "1" activo, "2" inactivo
    }
}
