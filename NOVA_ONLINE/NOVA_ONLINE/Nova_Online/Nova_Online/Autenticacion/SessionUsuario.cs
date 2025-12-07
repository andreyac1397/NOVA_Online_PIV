using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nova_Online.Modelos
{
    public static class SessionUsuario
    {
        public static string Id { get; set; }
        public static int Tipo { get; set; }
        public static void Limpiar() { Id = null; Tipo = 0; }
    }
}


