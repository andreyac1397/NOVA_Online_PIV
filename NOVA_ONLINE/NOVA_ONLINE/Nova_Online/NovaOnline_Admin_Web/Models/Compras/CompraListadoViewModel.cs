using System.Collections.Generic;

namespace NovaOnline_Admin_Web.Models.Compras
{
    public class CompraListadoViewModel
    {
        public string Filtro { get; set; }
        public string Orden { get; set; }
        public List<CompraItem> Lista { get; set; } = new List<CompraItem>();
        public string Mensaje { get; set; }
    }
}
