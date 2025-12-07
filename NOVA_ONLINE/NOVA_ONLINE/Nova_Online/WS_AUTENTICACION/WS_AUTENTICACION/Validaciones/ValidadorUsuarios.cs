using System;
using System.Text.RegularExpressions;

namespace WS_AUTENTICACION.Validaciones
{
    public static class ValidadorUsuarios
    {
        public static string ValidarNombreCompleto(string nombre, string primerApellido, string segundoApellido)
        {
            if (string.IsNullOrWhiteSpace(nombre) ||
                string.IsNullOrWhiteSpace(primerApellido) ||
                string.IsNullOrWhiteSpace(segundoApellido))
            {
                return "Nombre y apellidos no pueden estar vacíos";
            }

            if (ContieneNumeros(nombre) || ContieneNumeros(primerApellido) || ContieneNumeros(segundoApellido))
            {
                return "Nombre y apellidos no pueden contener números";
            }

            if (EsSoloEspacios(nombre) || EsSoloEspacios(primerApellido) || EsSoloEspacios(segundoApellido))
            {
                return "Nombre y apellidos no pueden ser solo espacios en blanco";
            }

            return null;
        }

        public static string ValidarContrasena(string contrasena)
        {
            if (contrasena.Length != 14)
                return "La contraseña debe tener exactamente 14 caracteres";

            bool tieneMayuscula = false;
            bool tieneMinuscula = false;
            bool tieneNumero = false;
            bool tieneEspecial = false;

            foreach (char c in contrasena)
            {
                if (char.IsUpper(c)) tieneMayuscula = true;
                if (char.IsLower(c)) tieneMinuscula = true;
                if (char.IsDigit(c)) tieneNumero = true;
                if (!char.IsLetterOrDigit(c)) tieneEspecial = true;
            }

            if (!tieneMayuscula) return "La contraseña debe tener al menos una letra mayúscula";
            if (!tieneMinuscula) return "La contraseña debe tener al menos una letra minúscula";
            if (!tieneNumero) return "La contraseña debe tener al menos un número";
            if (!tieneEspecial) return "La contraseña debe tener al menos un carácter especial";

            return null;
        }

        public static string ValidarCorreo(string correo)
        {
            if (string.IsNullOrWhiteSpace(correo))
                return "El correo electrónico no puede estar vacío";

            try
            {
                var addr = new System.Net.Mail.MailAddress(correo);
                return addr.Address == correo ? null : "Formato de correo electrónico inválido";
            }
            catch
            {
                return "Formato de correo electrónico inválido";
            }
        }

        public static string ValidarTipoUsuario(int tipo)
        {
            return (tipo == 1 || tipo == 2) ? null : "El tipo de usuario debe ser 1 (empleado) o 2 (cliente)";
        }

        public static string ValidarEstado(string estado, bool esUsuarioNuevo = false)
        {
            if (esUsuarioNuevo && estado != "Activo")
                return "Los usuarios nuevos deben tener estado 'Activo'";

            return (estado == "Activo" || estado == "Inactivo") ? null : "El estado debe ser 'Activo' o 'Inactivo'";
        }

        //Metodos auxiliares privados
        private static bool ContieneNumeros(string texto)
        {
            foreach (char c in texto)
            {
                if (char.IsDigit(c)) return true;
            }
            return false;
        }

        private static bool EsSoloEspacios(string texto)
        {
            return string.IsNullOrWhiteSpace(texto) && texto != null;
        }
    }
}