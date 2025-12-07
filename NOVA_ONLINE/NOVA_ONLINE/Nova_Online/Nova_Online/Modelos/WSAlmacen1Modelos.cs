namespace Nova_Online.Modelos
{
    // Operación del mantenimiento de productos
    public enum TipoTransaccion
    {
        AGREGAR,
        MODIFICAR,
        BORRAR
    }

    // Lo que la UI envía al WS de Almacén 1
    public class ProductoReq
    {
        public TipoTransaccion TipoTransaccion { get; set; }
        public string NumeroProducto { get; set; } = "";
        public string NombreProducto { get; set; } = "";
        public decimal Precio { get; set; }
    }

    // Respuesta genérica del WS
    public class ResultadoWS
    {
        public bool Ok { get; set; }
        public string Mensaje { get; set; } = "";
    }
}
