using System.Collections.Generic;

namespace NovaOnline_Admin_Web.Models.Compras
{

    public class CompraDetalleViewModel
    {
        public string NumeroIngreso { get; set; }
        public string FechaCompra { get; set; }
        public string CedulaJuridica { get; set; }
        public string NombreEmpresa { get; set; }

        public List<ProductoDetalleItem> Productos { get; set; }
    }

    public class ProductoDetalleItem
    {
        public string CodigoProducto { get; set; }
        public string NombreProducto { get; set; }
        public int Cantidad { get; set; }
    }
}