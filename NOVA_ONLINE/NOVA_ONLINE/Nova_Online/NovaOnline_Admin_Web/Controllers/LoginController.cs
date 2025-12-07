using Microsoft.AspNetCore.Mvc;
using NovaOnline_Admin_Web.Models;
using NovaOnline_Admin_Web.Utilidades;
using WS_AUTENTICACION;
using Microsoft.AspNetCore.Http;

namespace NovaOnline_Admin_Web.Controllers
{
    public class LoginController : Controller
    {
        [HttpGet]
        public IActionResult Login()
        {
            return View(new LoginViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel modelo)
        {
            if (string.IsNullOrWhiteSpace(modelo.Usuario) ||
                string.IsNullOrWhiteSpace(modelo.Contrasena))
            {
                modelo.MensajeError = "Debe completar todos los campos.";
                return View(modelo);
            }

            try
            {
                // 🔐 Encriptar usuario y contraseña igual que el WS
                string usuarioEnc = EncriptacionHelper.Encriptar(modelo.Usuario);
                string contraEnc = EncriptacionHelper.Encriptar(modelo.Contrasena);

                var cliente = new WebService1SoapClient(
                    WebService1SoapClient.EndpointConfiguration.WebService1Soap
                );

                // ============================================================
                // 1️⃣ INTENTAR COMO ADMIN
                // ============================================================
                var respuesta = await cliente.AutenticarUsuarioAsync(usuarioEnc, contraEnc, 1);
                var result = respuesta.Body.AutenticarUsuarioResult;

                // ============================================================
                // 2️⃣ SI FALLA → INTENTAR COMO CLIENTE
                // ============================================================
                if (!result.Resultado)
                {
                    respuesta = await cliente.AutenticarUsuarioAsync(usuarioEnc, contraEnc, 2);
                    result = respuesta.Body.AutenticarUsuarioResult;
                }

                // ============================================================
                // 3️⃣ SI SIGUE FALLANDO → ERROR
                // ============================================================
                if (!result.Resultado)
                {
                    modelo.MensajeError = result.Mensaje ?? "Usuario o contraseña incorrectos.";
                    return View(modelo);
                }

                // ============================================================
                // 4️⃣ GUARDAR EN SESIÓN
                // ============================================================
                if (result.Usuario != null)
                {
                    string nombreCompleto =
                        $"{result.Usuario.Nombre} {result.Usuario.PrimerApellido} {result.Usuario.SegundoApellido}";

                    HttpContext.Session.SetString("NombreUsuario", nombreCompleto);
                    HttpContext.Session.SetInt32("TipoUsuario", result.Usuario.Tipo);
                    HttpContext.Session.SetString("UsuarioID", result.Usuario.Id); // ⭐ IMPORTANTE
                }
                else
                {
                    HttpContext.Session.SetString("NombreUsuario", modelo.Usuario);
                    HttpContext.Session.SetInt32("TipoUsuario", 0);
                }

                // ============================================================
                // 5️⃣ REDIRECCIONAR SEGÚN ROL
                // ============================================================
                if (result.Usuario.Tipo == 1)   // ADMIN
                    return RedirectToAction("Dashboard", "Home");


                if (result.Usuario.Tipo == 2)   // CLIENTE
                    return RedirectToAction("ClientePanel", "Home");

                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                modelo.MensajeError = "Error al conectar con el servidor: " + ex.Message;
                return View(modelo);
            }
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
