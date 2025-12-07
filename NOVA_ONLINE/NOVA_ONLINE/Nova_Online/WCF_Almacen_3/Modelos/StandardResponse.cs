using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WCF_Almacen_3.Modelos
{
    public class StandardResponse
    {
        public bool Resultado { get; set; }
        public string Mensaje { get; set; }
        public string FechaRespuesta { get; set; }
    }
}
