using System;
using System.ServiceModel;
using WCF_Almacen_3.Modelos;

namespace WCF_Almacen_3
{
    [ServiceContract]
    public interface ICompras
    {
        // Registrar una compra (YA EXISTE)
        [OperationContract]
        StandardResponse RegistrarCompra(CompraRequest request);

        // === NUEVO MÉTODO PARA LISTAR COMPRAS ===
        [OperationContract]
        StandardResponse ListarCompras();

        [OperationContract]
        StandardResponse ObtenerDetalleCompra(string numeroIngreso);

    }
}
