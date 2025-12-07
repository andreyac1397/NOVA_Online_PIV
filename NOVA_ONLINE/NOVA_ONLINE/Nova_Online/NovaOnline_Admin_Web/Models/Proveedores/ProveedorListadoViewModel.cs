using System.Collections.Generic;
using WebNovaOnline.Models.Proveedores;

namespace NovaOnline_Admin_Web.Models.Proveedores
{
    public class ProveedorListadoViewModel
    {
        public string Filtro { get; set; }
        public string Mensaje { get; set; }

        public string OrdenActual { get; set; }


        public List<ProveedorModel> Proveedores { get; set; }
    }
}
