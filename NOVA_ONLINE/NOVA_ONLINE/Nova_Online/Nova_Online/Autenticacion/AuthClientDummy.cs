using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nova_Online.Modelos;
using Nova_Online.Autenticacion;

namespace Nova_Online.Auth
{
    // Implementación temporal para compilar y probar la UI.
    // Tu compañero luego la reemplaza por el cliente real del WS.
    public sealed class AuthClientDummy : IAuthClient
    {
        public LoginDto.LoginResponse Login(LoginDto.LoginRequest req)
        {
            if (req == null)
                return new LoginDto.LoginResponse { Resultado = false, Mensaje = "Solicitud nula." };

            if (string.IsNullOrWhiteSpace(req.Usuario) || string.IsNullOrWhiteSpace(req.Contrasena))
                return new LoginDto.LoginResponse { Resultado = false, Mensaje = "Usuario y contraseña son obligatorios." };

            if (req.Tipo != 1 && req.Tipo != 2)
                return new LoginDto.LoginResponse { Resultado = false, Mensaje = "Tipo de usuario inválido (1 o 2)." };

            // Simulaciones simples:
            if (string.Equals(req.Contrasena.Trim(), "bad", StringComparison.OrdinalIgnoreCase))
                return new LoginDto.LoginResponse { Resultado = false, Mensaje = "Usuario y/o contraseña incorrectos." };

            if (string.Equals(req.Usuario.Trim(), "inactivo", StringComparison.OrdinalIgnoreCase))
                return new LoginDto.LoginResponse { Resultado = false, Mensaje = "Usuario inactivo." };

            return new LoginDto.LoginResponse
            {
                Resultado = true,
                Id = (req.Tipo == 1) ? "EMP-0001" : "CLI-0001",
                Mensaje = "Exitoso"
            };
        }
    }
}
