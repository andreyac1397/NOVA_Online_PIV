using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Nova_Online
{
    public class Validacion_Productos
    {
        // Validar opción del ComboBox (1 o 2)
        public static bool TipoValido(string valor)
        {
            return valor == "1" || valor == "2";
        }

        // Validar número de producto (máx 10 dígitos)
        public static bool NumeroProductoValido(string valor)
        {
            return !string.IsNullOrWhiteSpace(valor) && Regex.IsMatch(valor, @"^\d{1,10}$");
        }

        // Validar nombre (máx 90 caracteres, no vacío)
        public static bool NombreValido(string nombre)
        {
            return !string.IsNullOrWhiteSpace(nombre) && nombre.Length <= 90;
        }

        // Validar precio (decimal positivo)
        public static bool PrecioValido(string valor, out decimal precio)
        {
            return decimal.TryParse(valor, out precio) && precio >= 0;
        }
    }
}
