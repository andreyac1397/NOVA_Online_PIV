namespace NovaOnline_Admin_Web.Models.Productos
{
    public class ProductoViewModel
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public decimal Precio { get; set; }

        // NUEVO -> requerido por el listado
        public int Existencia { get; set; }
    }
}
