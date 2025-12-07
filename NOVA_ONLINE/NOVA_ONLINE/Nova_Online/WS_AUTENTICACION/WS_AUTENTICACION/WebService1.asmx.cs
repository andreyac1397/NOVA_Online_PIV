using MongoDB.Driver;
using Newtonsoft.Json;
using System;
using System.IO;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using System.Web.Services;
using WS_AUTENTICACION.Data;
using WS_AUTENTICACION.Encriptacion;
using WS_AUTENTICACION.Models;
using WS_AUTENTICACION.Utils;
using WS_AUTENTICACION.Validaciones;

namespace WS_AUTENTICACION
{
    [WebService(Namespace = "http://novaonline.com/ws/autenticacion/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    public class WebService1 : System.Web.Services.WebService
    {
        private readonly MongoConnect _mongoConnect = new MongoConnect();

        // ============================================================
        // HELLOWORLD
        // ============================================================
        [WebMethod]
        public string HelloWorld()
        {
            return "🚀 Servicio de Autenticación WS_AUTENTICACION funcionando!";
        }

        [WebMethod]
        public string ProbarConexionMongoDB()
        {
            try
            {
                var totalUsuarios = _mongoConnect.Usuarios.CountDocuments(Builders<Usuarios>.Filter.Empty);
                return $"CONEXIÓN EXITOSA a MongoDB!\nBase de datos: WS_AUTENTICACION\nTotal de usuarios: {totalUsuarios}";
            }
            catch (Exception ex)
            {
                return $"ERROR de conexión:\n{ex.Message}";
            }
        }

        // ============================================================
        // 🔥 LOGIN
        // ============================================================
        [WebMethod]
        public RespuestaAutenticacion AutenticarUsuario(string usuarioEncriptado, string contrasenaEncriptada, int tipoUsuario)
        {
            try
            {
                string usuarioPlano = SafeDesencriptar(usuarioEncriptado);
                string contrasenaPlano = SafeDesencriptar(contrasenaEncriptada);

                string usuarioCifradoBD = EncriptacionHelper.Encriptar(usuarioPlano);

                var usuario = _mongoConnect.Usuarios
                    .Find(u => u.Usuario == usuarioCifradoBD && u.Tipo == tipoUsuario && u.Estado == "Activo")
                    .FirstOrDefault();

                if (usuario == null)
                    return new RespuestaAutenticacion { Resultado = false, Mensaje = "Usuario no encontrado" };

                if (contrasenaPlano != EncriptacionHelper.Desencriptar(usuario.Contrasena))
                    return new RespuestaAutenticacion { Resultado = false, Mensaje = "Contraseña incorrecta" };

                // 🔥 Limpiar contraseña antes de enviar el usuario al cliente
                usuario.Contrasena = null;

                return new RespuestaAutenticacion
                {
                    Resultado = true,
                    Id = usuario.Identificacion,
                    Mensaje = "Exitoso",
                    Usuario = usuario
                };
            }
            catch (Exception ex)
            {
                return new RespuestaAutenticacion { Resultado = false, Mensaje = $"Error: {ex.Message}" };
            }
        }



        // ============================================================
        // 🔥 CREAR USUARIO (Versión COMPLETA, NO la autogenerada)
        // ============================================================
        [WebMethod]
        public RespuestaGeneral CrearUsuario(
            string identificacion,
            string nombre,
            string primerApellido,
            string segundoApellido,
            string correo,
            string usuarioEncriptado,
            string contrasenaEncriptada,
            string estado,
            int tipo)
        {
            try
            {
                string usuarioPlano = SafeDesencriptar(usuarioEncriptado);
                string contrasenaPlano = SafeDesencriptar(contrasenaEncriptada);

                var existe = _mongoConnect.Usuarios
                    .Find(u => u.Usuario == EncriptacionHelper.Encriptar(usuarioPlano) ||
                               u.Identificacion == identificacion)
                    .FirstOrDefault();

                if (existe != null)
                    return new RespuestaGeneral { Resultado = false, Mensaje = "Usuario ya existe" };

                var nuevo = new Usuarios
                {
                    Identificacion = identificacion,
                    Nombre = nombre,
                    PrimerApellido = primerApellido,
                    SegundoApellido = segundoApellido,
                    Correo = correo,
                    Usuario = EncriptacionHelper.Encriptar(usuarioPlano),
                    Contrasena = EncriptacionHelper.Encriptar(contrasenaPlano),
                    Estado = estado,
                    Tipo = tipo,
                    FechaCreacion = DateTime.Now
                };

                _mongoConnect.Usuarios.InsertOne(nuevo);

                return new RespuestaGeneral { Resultado = true, Mensaje = "Usuario creado exitosamente" };
            }
            catch (Exception ex)
            {
                return new RespuestaGeneral { Resultado = false, Mensaje = ex.Message };
            }
        }


        // ============================================================
        // 🔥 MODIFICAR USUARIO
        // ============================================================
        [WebMethod]
        public RespuestaGeneral ModificarUsuario(
            string identificacion,
            string nombre,
            string primerApellido,
            string segundoApellido,
            string correo,
            string usuarioEncriptado,
            string contrasenaEncriptada,
            string estado)
        {
            try
            {
                string usuarioPlano = SafeDesencriptar(usuarioEncriptado);
                string contrasenaPlano = SafeDesencriptar(contrasenaEncriptada);

                var usuario = _mongoConnect.Usuarios
                    .Find(u => u.Identificacion == identificacion)
                    .FirstOrDefault();

                if (usuario == null)
                    return new RespuestaGeneral { Resultado = false, Mensaje = "Usuario no encontrado" };

                var update = Builders<Usuarios>.Update
                    .Set(u => u.Nombre, nombre)
                    .Set(u => u.PrimerApellido, primerApellido)
                    .Set(u => u.SegundoApellido, segundoApellido)
                    .Set(u => u.Correo, correo)
                    .Set(u => u.Usuario, EncriptacionHelper.Encriptar(usuarioPlano))
                    .Set(u => u.Contrasena, EncriptacionHelper.Encriptar(contrasenaPlano))
                    .Set(u => u.Estado, estado);

                _mongoConnect.Usuarios.UpdateOne(u => u.Identificacion == identificacion, update);

                return new RespuestaGeneral { Resultado = true, Mensaje = "Usuario modificado" };
            }
            catch (Exception ex)
            {
                return new RespuestaGeneral { Resultado = false, Mensaje = ex.Message };
            }
        }


        // ============================================================
        // 🔥 CAMBIAR ESTADO
        // ============================================================
        [WebMethod]
        public RespuestaGeneral CambiarEstadoUsuario(string identificacion, string estado)
        {
            try
            {
                var result = _mongoConnect.Usuarios.UpdateOne(
                    u => u.Identificacion == identificacion,
                    Builders<Usuarios>.Update.Set(u => u.Estado, estado));

                if (result.ModifiedCount == 0)
                    return new RespuestaGeneral { Resultado = false, Mensaje = "Usuario no encontrado" };

                return new RespuestaGeneral { Resultado = true, Mensaje = "Estado actualizado" };
            }
            catch (Exception ex)
            {
                return new RespuestaGeneral { Resultado = false, Mensaje = ex.Message };
            }
        }


        // ============================================================
        // 🔥 LISTAR USUARIOS
        // ============================================================
        [WebMethod]
        public Usuarios[] ListarUsuarios_Objeto()
        {
            var lista = _mongoConnect.Usuarios.Find(_ => true).ToList();

            foreach (var u in lista)
            {
                u.Usuario = SafeDesencriptar(u.Usuario);
                u.Contrasena = null;
            }

            return lista.ToArray();
        }


        // ============================================================
        // 🔥 CREAR USUARIO (CON CONTRASEÑA AUTOMÁTICA ADM5)
        // ============================================================
        [WebMethod]
        public RespuestaGeneral CrearUsuario_Autogenerado(
            string identificacion,
            string nombre,
            string primerApellido,
            string segundoApellido,
            string correo,
            string usuarioEncriptado,
            int tipo)
        {
            try
            {
                string usuarioPlano = SafeDesencriptar(usuarioEncriptado);

                string contrasenaGenerada = GenerarContrasenaAutomatica();

                var nuevo = new Usuarios
                {
                    Identificacion = identificacion,
                    Nombre = nombre,
                    PrimerApellido = primerApellido,
                    SegundoApellido = segundoApellido,
                    Correo = correo,
                    Usuario = EncriptacionHelper.Encriptar(usuarioPlano),
                    Contrasena = EncriptacionHelper.Encriptar(contrasenaGenerada),
                    Estado = "Activo",
                    Tipo = tipo,
                    FechaCreacion = DateTime.Now
                };

                _mongoConnect.Usuarios.InsertOne(nuevo);

                EnviarCorreoBienvenida(correo, usuarioPlano, contrasenaGenerada);

                return new RespuestaGeneral { Resultado = true, Mensaje = "Usuario creado exitosamente" };
            }
            catch (Exception ex)
            {
                return new RespuestaGeneral { Resultado = false, Mensaje = ex.Message };
            }
        }


        // ============================================================
        // 🔥 CORREO
        // ============================================================
        private void EnviarCorreoBienvenida(string correoDestino, string usuario, string contrasena)
        {
            try
            {
                string correoEmisor = System.Configuration.ConfigurationManager.AppSettings["Correo_Emisor"];
                string claveEmisor = System.Configuration.ConfigurationManager.AppSettings["Correo_Contrasena"];
                string nombreEmisor = System.Configuration.ConfigurationManager.AppSettings["Correo_Nombre"];

                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(correoEmisor, nombreEmisor);
                mail.To.Add(correoDestino);
                mail.Subject = "Bienvenido a NovaOnline";
                mail.Body = $"Hola {usuario},\n\nTu cuenta ha sido creada.\n\nUsuario: {usuario}\nContraseña temporal: {contrasena}\n\nPor favor cambia tu contraseña al ingresar.";
                mail.IsBodyHtml = false;

                SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587);
                smtp.Credentials = new System.Net.NetworkCredential(correoEmisor, claveEmisor);
                smtp.EnableSsl = true;

                smtp.Send(mail);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("ERROR SMTP: " + ex.Message);
            }
        }


        // ============================================================
        // 🔥 FUNCIONES AUXILIARES
        // ============================================================
        private string SafeDesencriptar(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return texto;

            if (!EsBase64(texto))
                return texto;

            try { return EncriptacionHelper.Desencriptar(texto); }
            catch { return texto; }
        }

        private bool EsBase64(string s)
        {
            if (string.IsNullOrWhiteSpace(s))
                return false;

            // La longitud debe ser múltiplo de 4
            if (s.Length % 4 != 0)
                return false;

            try
            {
                Convert.FromBase64String(s);
                return true;
            }
            catch
            {
                return false;
            }
        }


        private string GenerarContrasenaAutomatica()
        {
            const string mayus = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            const string minus = "abcdefghijklmnopqrstuvwxyz";
            const string nums = "0123456789";
            const string esp = "!@#$%&*?+-=";

            string baseChars = mayus + minus + nums + esp;
            Random r = new Random();
            char[] pass = new char[14];

            for (int i = 0; i < pass.Length; i++)
                pass[i] = baseChars[r.Next(baseChars.Length)];

            return new string(pass);
        }
    }
}
