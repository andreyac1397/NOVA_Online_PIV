// ClientesWS/AutenticacionClient.cs
using System;
using System.IO;
using System.Text;
using System.ServiceModel;
using System.Security.Cryptography;

using Nova_Online.Modelos;                 // LoginDto.*
using Nova_Online.Autenticacion;           // IAuthClient
using RefAuth = Nova_Online.RefAutenticacion;  // Service Reference (ASMX)

namespace Nova_Online.ClientesWS
{
    /// <summary>
    /// Cliente del WS de Autenticación (ASMX).
    /// Siempre cifra usuario/contraseña antes de enviar (Login, Crear, Modificar).
    /// </summary>
    public sealed class AutenticacionClient : IAuthClient, IDisposable
    {
        private readonly string _endpointOverride;

        public AutenticacionClient(string endpointOverride = null)
        {
            _endpointOverride = endpointOverride;
        }
        



        // ========= LOGIN =========
        public LoginDto.LoginResponse Login(LoginDto.LoginRequest req)
        {
            if (req == null)
                return new LoginDto.LoginResponse { Resultado = false, Mensaje = "Solicitud nula." };

            string usuarioEnc = AesEncryptToBase64(req.Usuario ?? string.Empty);
            string contrasenaEnc = AesEncryptToBase64(req.Contrasena ?? string.Empty);

            using (var cli = CreateClient())
            {
                var wsResp = cli.AutenticarUsuario(usuarioEnc, contrasenaEnc, req.Tipo);
                return new LoginDto.LoginResponse
                {
                    Resultado = wsResp.Resultado,
                    Id = wsResp.Id,
                    Mensaje = wsResp.Mensaje
                };
            }
        }

        // ========= REGISTRO =========
        public RefAuth.RespuestaGeneral RegistrarUsuario(
            string identificacion,
            string nombre,
            string primerApellido,
            string segundoApellido,
            string correo,
            string usuarioPlano,
            string contrasenaPlano,
            string estado,
            int tipo)
        {
            using (var cli = CreateClient())
            {
                string usuarioEnc = AesEncryptToBase64(usuarioPlano ?? string.Empty);
                string contrasenaEnc = AesEncryptToBase64(contrasenaPlano ?? string.Empty);

                return cli.CrearUsuario(
                    identificacion,
                    nombre,
                    primerApellido,
                    segundoApellido,
                    correo,
                    usuarioEnc,
                    contrasenaEnc,
                    estado,
                    tipo
                );
            }
        }

        // ========= MODIFICAR =========
        public RefAuth.RespuestaGeneral ModificarUsuario(
            string identificacion,
            string nombre,
            string primerApellido,
            string segundoApellido,
            string correo,
            string usuarioPlano,
            string contrasenaPlano)
        {
            using (var cli = CreateClient())
            {
                string usuarioEnc = AesEncryptToBase64(usuarioPlano ?? string.Empty);
                string contrasenaEnc = AesEncryptToBase64(contrasenaPlano ?? string.Empty);

                return cli.ModificarUsuario(
                    identificacion,
                    nombre,
                    primerApellido,
                    segundoApellido,
                    correo,
                    usuarioEnc,
                    contrasenaEnc
                );
            }
        }

        // ========= CAMBIAR ESTADO =========
        public RefAuth.RespuestaGeneral CambiarEstadoUsuario(string identificacion, string estado)
        {
            using (var cli = CreateClient())
            {
                return cli.CambiarEstadoUsuario(identificacion, estado);
            }
        }

        // ========= PRUEBAS =========
        public string ProbarServicio()
        {
            using (var cli = CreateClient()) { return cli.HelloWorld(); }
        }

        public string ProbarConexionMongo()
        {
            using (var cli = CreateClient()) { return cli.ProbarConexionMongoDB(); }
        }

        // ========= Infra =========
        public void Dispose() { /* nada que liberar */ }

        private RefAuth.WebService1SoapClient CreateClient()
        {
            var client = new RefAuth.WebService1SoapClient();
            if (!string.IsNullOrWhiteSpace(_endpointOverride))
            {
                client.Endpoint.Address = new EndpointAddress(_endpointOverride); // ej: https://localhost:44323/WebService1.asmx
            }
            return client;
        }

        // ========= Cifrado idéntico al WS (compatible C# 7.3) =========
        private const string CLAVE = "NovaOnline";
        private const int ITER = 10000;
        private const int KEY_BYTES = 32; // AES-256
        private static readonly byte[] IV = Encoding.UTF8.GetBytes("1234567890123456"); // 16 bytes
        private static readonly byte[] SALT = Encoding.UTF8.GetBytes("NovaOnlineDeriv");

        private static string AesEncryptToBase64(string plain)
        {
            if (string.IsNullOrEmpty(plain)) return plain;

            using (var aes = Aes.Create())
            {
                using (var kdf = new Rfc2898DeriveBytes(CLAVE, SALT, ITER))

                {
                    aes.Key = kdf.GetBytes(KEY_BYTES);
                }
                aes.IV = IV;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                using (var ms = new MemoryStream())
                {
                    using (var cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        using (var sw = new StreamWriter(cs))
                        {
                            sw.Write(plain);
                        }
                    }
                    return Convert.ToBase64String(ms.ToArray());
                }
            }
        }
    }
}
