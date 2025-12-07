using System.Collections.Generic;
using WebNovaOnline.Models.Proveedores;

namespace NovaOnline_Admin_Web.Models.Proveedores
{
    public class ProveedorViewModel
    {
        // Para agregar o modificar
        public ProveedorModel Proveedor { get; set; } = new ProveedorModel();

        // Para mostrar errores en el formulario
        public List<string> Errores { get; set; } = new List<string>();

        // Mensaje de éxito
        public string Mensaje { get; set; }
    }
}
