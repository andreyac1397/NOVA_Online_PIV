using RefAlmacen;

namespace NovaOnline_Admin_Web.Models.Productos
{
    public class ProductoListadoViewModel
    {
        public ProductoListadoItem[] Productos { get; set; }

        // Puedes tener más cosas si querés (mensajes, filtros, etc):
        public string Mensaje { get; set; }
        public string Filtro { get; set; }
    }
}
