using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nova_Online.Modelos
{
    // Request “limpio” para tu UI
    public class MantenerProveedorRequestDto
    {
        // "Agregar" | "Modificar" | "Estado"  (o "1","2","3")
        public string TipoTransaccion { get; set; }

        public string CedulaJuridica { get; set; }  // 10 dígitos
        public string NombreEmpresa { get; set; }
        public string NombreContacto { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }
        public bool Estado { get; set; }  // true=Activo, false=Inactivo
    }

    // Respuesta estándar
    public class MantenerProveedorResponseDto
    {
        public bool Resultado { get; set; }
        public string Mensaje { get; set; }
    }
}
