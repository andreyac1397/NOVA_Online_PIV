using System.Collections.Generic;
using System.Net.Mail;

namespace WebNovaOnline.Validaciones
{
    public static class UsuarioValidador
    {
        public static List<string> ValidarCrear(
            string identificacion,
            string nombre,
            string primerApellido,
            string segundoApellido,
            string correo,
            string usuario,
            string contrasena,
            int tipo)
        {
            var errores = new List<string>();

            if (string.IsNullOrWhiteSpace(identificacion))
                errores.Add("La identificación es obligatoria.");

            if (string.IsNullOrWhiteSpace(nombre))
                errores.Add("El nombre es obligatorio.");

            if (string.IsNullOrWhiteSpace(primerApellido))
                errores.Add("El primer apellido es obligatorio.");

            if (string.IsNullOrWhiteSpace(usuario))
                errores.Add("El usuario es obligatorio.");
            else if (usuario.Length < 3)
                errores.Add("El usuario debe tener al menos 3 caracteres.");

            if (string.IsNullOrWhiteSpace(contrasena))
                errores.Add("La contraseña es obligatoria.");
            else if (contrasena.Length < 6)
                errores.Add("La contraseña debe tener mínimo 6 caracteres.");

            // Email
            try
            {
                var _ = new MailAddress(correo);
            }
            catch
            {
                errores.Add("El correo electrónico no es válido.");
            }

            // Tipo
            if (tipo != 1 && tipo != 2)
                errores.Add("El tipo debe ser 1 (Admin) o 2 (Cliente).");

            return errores;
        }
    }
}
