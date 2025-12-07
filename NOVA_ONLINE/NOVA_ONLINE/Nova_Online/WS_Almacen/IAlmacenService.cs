using System.Runtime.Serialization;
using System.ServiceModel;

namespace WS_Almacen
{
    [ServiceContract(Namespace = "http://novaonline/almacen")]
    public interface IAlmacenService
    {
        // Mantener (insertar / modificar / borrar) – va por JAVA
        [OperationContract]
        MantenerProductoResponse MantenerProducto(MantenerProductoRequest request);

        // Listar productos – va DIRECTO a SQL Server (SP sp_Almacen1_ListarProductos)
        [OperationContract]
        ProductoListadoItem[] ListarProductos();
    }

    // ==========================================
    //  DTOs / DataContracts
    // ==========================================

    [DataContract]
    public class MantenerProductoRequest
    {
        [DataMember(IsRequired = true)]
        public string TipoTransaccion { get; set; }   // "INGRESO", "MODIFICAR", "BORRAR"

        [DataMember(IsRequired = true)]
        public string NumeroProducto { get; set; }    // código (puede venir sin ceros a la izquierda)

        [DataMember(IsRequired = true)]
        public string NombreProducto { get; set; }    // hasta 90 chars

        [DataMember(IsRequired = true)]
        public decimal Precio { get; set; }           // 175000.00, etc.
    }

    [DataContract]
    public class MantenerProductoResponse
    {
        [DataMember]
        public bool Resultado { get; set; }           // true = OK

        [DataMember]
        public string Mensaje { get; set; }           // "EXITOSO..." o "ERROR..."
    }

    // === LO QUE USA LA LISTA DESDE LA UI ===
    [DataContract]
    public class ProductoListadoItem
    {
        [DataMember]
        public string Codigo { get; set; }

        [DataMember]
        public string Nombre { get; set; }

        [DataMember]
        public decimal Precio { get; set; }

        [DataMember]
        public int Existencia { get; set; }
    }
}
