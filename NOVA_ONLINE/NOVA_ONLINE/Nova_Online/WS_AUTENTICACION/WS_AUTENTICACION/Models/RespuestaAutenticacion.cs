using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WS_AUTENTICACION.Models
{
    public class RespuestaAutenticacion
    {
        public bool Resultado { get; set; }
        public string Id { get; set; }
        public string Mensaje { get; set; }
        public Usuarios Usuario { get; set; }

    }
}