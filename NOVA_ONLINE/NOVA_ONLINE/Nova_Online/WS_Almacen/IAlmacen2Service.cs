using System.Collections.Generic;
using System.Runtime.Serialization;
using System.ServiceModel;

namespace WS_Almacen
{
    [ServiceContract(Namespace = "http://novaonline/almacen2")]
    public interface IAlmacen2Service
    {
        [OperationContract]
        MantenerProveedorResponse MantenerProveedor(MantenerProveedorRequest req);

        // NUEVO → LISTAR PROVEEDORES
        [OperationContract]
        List<ProveedorDTO> ListarProveedores();
    }

    // ============================================
    // REQUEST PARA AGREGAR/MODIFICAR/ELIMINAR
    // ============================================
    [DataContract]
    public class MantenerProveedorRequest
    {
        [DataMember(IsRequired = true)]
        public string TipoTransaccion { get; set; } // AGREGAR|MODIFICAR|BORRAR o 1|2|3

        [DataMember(IsRequired = true)]
        public string CedulaJuridica { get; set; } // 10 dígitos

        // Solo para AGREGAR/MODIFICAR
        [DataMember(EmitDefaultValue = false)]
        public string NombreEmpresa { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public string NombreContacto { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public string Telefono { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public string Correo { get; set; }

        [DataMember(EmitDefaultValue = false)]
        public string Estado { get; set; } // ACTIVO/INACTIVO o A/I
    }

    // ============================================
    // RESPONSE PARA MANTENERPROVEEDOR
    // ============================================
    [DataContract]
    public class MantenerProveedorResponse
    {
        [DataMember]
        public bool Resultado { get; set; }

        [DataMember]
        public string Mensaje { get; set; }
    }

    // ============================================
    // DTO NUEVO PARA LISTAR PROVEEDORES
    // ============================================
    [DataContract]
    public class ProveedorDTO
    {
        [DataMember] public string CedulaJuridica { get; set; }
        [DataMember] public string NombreEmpresa { get; set; }
        [DataMember] public string NombreContacto { get; set; }
        [DataMember] public string Telefono { get; set; }
        [DataMember] public string Correo { get; set; }
        [DataMember] public string Estado { get; set; }
    }
}
