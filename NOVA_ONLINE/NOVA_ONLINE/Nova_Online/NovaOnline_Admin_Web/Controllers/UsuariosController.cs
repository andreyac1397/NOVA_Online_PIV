using Microsoft.AspNetCore.Mvc;
using NovaOnline_Admin_Web.Utilidades;
using WS_AUTENTICACION;
using WebNovaOnline.Models.Usuarios;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebNovaOnline.Controllers
{
    public class UsuariosController : Controller
    {
        private readonly WebService1SoapClient _ws;

        public UsuariosController()
        {
            _ws = new WebService1SoapClient(WebService1SoapClient.EndpointConfiguration.WebService1Soap);
        }

        // ============================================================
        // LISTAR USUARIOS + FILTROS
        // ============================================================
        public async Task<IActionResult> Index(string filtro, int tipo = 0)
        {
            var listaFinal = new List<UsuarioModel>();

            try
            {
                var respuesta = await _ws.ListarUsuarios_ObjetoAsync();
                var listaWS = respuesta.Body.ListarUsuarios_ObjetoResult;

                if (listaWS != null)
                {
                    foreach (var u in listaWS)
                    {
                        listaFinal.Add(new UsuarioModel
                        {
                            Identificacion = u.Identificacion,
                            NombreCompleto = $"{u.Nombre} {u.PrimerApellido} {u.SegundoApellido}",
                            Correo = u.Correo,
                            Estado = u.Estado,
                            Tipo = u.Tipo,
                            TipoDescripcion = u.Tipo == 1 ? "Administrador" : "Cliente"
                        });
                    }
                }

                // Aplicar filtros
                if (!string.IsNullOrWhiteSpace(filtro))
                {
                    string f = filtro.Trim().ToLower();

                    listaFinal = listaFinal.Where(u =>
                        u.Identificacion.ToLower().Contains(f) ||
                        u.NombreCompleto.ToLower().Contains(f) ||
                        u.Correo.ToLower().Contains(f)
                    ).ToList();
                }

                if (tipo != 0)
                    listaFinal = listaFinal.Where(u => u.Tipo == tipo).ToList();

                ViewBag.Filtro = filtro;
                ViewBag.Tipo = tipo;
                ViewBag.Mensaje = TempData["Mensaje"];
            }
            catch (System.Exception ex)
            {
                ViewBag.Mensaje = "Error al listar usuarios: " + ex.Message;
            }

            return View(listaFinal);
        }

        // ============================================================
        // NUEVO USUARIO (GET)
        // ============================================================
        public IActionResult Nuevo()
        {
            return View(new UsuarioCrearModel());
        }

        // ============================================================
        // CREAR USUARIO (POST)
        // ============================================================
        [HttpPost]
        public async Task<IActionResult> Crear(UsuarioCrearModel modelo)
        {
            if (!ModelState.IsValid)
                return View("Nuevo", modelo);

            try
            {
                // ⚠ IMPORTANTE: YA NO GENERAMOS CONTRASEÑA AQUÍ.
                // Solo enviamos datos básicos.
                var respuesta = await _ws.CrearUsuario_AutogeneradoAsync(
                    modelo.Identificacion,
                    modelo.Nombre,
                    modelo.PrimerApellido,
                    modelo.SegundoApellido,
                    modelo.Correo,
                    modelo.Usuario,
                    modelo.Tipo
                );

                var result = respuesta.Body.CrearUsuario_AutogeneradoResult;

                if (result.Resultado)
                {
                    TempData["Mensaje"] = "¡Usuario creado exitosamente! Se envió la contraseña por correo.";
                    return RedirectToAction("Index");
                }

                ModelState.AddModelError("", result.Mensaje);
            }
            catch (System.Exception ex)
            {
                ModelState.AddModelError("", "Error al crear usuario: " + ex.Message);
            }

            return View("Nuevo", modelo);
        }

        // ============================================================
        // EDITAR USUARIO (GET)
        // ============================================================
        public async Task<IActionResult> Editar(string identificacion)
        {
            if (string.IsNullOrWhiteSpace(identificacion))
                return RedirectToAction("Index");

            try
            {
                var resp = await _ws.ListarUsuarios_ObjetoAsync();
                var lista = resp.Body.ListarUsuarios_ObjetoResult;

                var u = lista.FirstOrDefault(x => x.Identificacion == identificacion);

                if (u == null)
                {
                    TempData["Mensaje"] = "No se encontró el usuario.";
                    return RedirectToAction("Index");
                }

                var modelo = new UsuarioModificarModel
                {
                    Identificacion = u.Identificacion,
                    Nombre = u.Nombre,
                    PrimerApellido = u.PrimerApellido,
                    SegundoApellido = u.SegundoApellido,
                    Correo = u.Correo,
                    Tipo = u.Tipo,
                    Estado = u.Estado
                };

                return View("Editar", modelo);
            }
            catch (System.Exception ex)
            {
                TempData["Mensaje"] = "Error al cargar usuario: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        // ============================================================
        // EDITAR USUARIO (POST)
        // ============================================================
        [HttpPost]
        public async Task<IActionResult> Editar(UsuarioModificarModel modelo)
        {
            if (!ModelState.IsValid)
                return View("Editar", modelo);

            try
            {
                // Valores dummy porque NO queremos cambiar usuario/contraseña
                string usuarioEnc = EncriptacionHelper.Encriptar(modelo.Identificacion);
                string contrasenaEnc = EncriptacionHelper.Encriptar("SIN_CAMBIO");

                var resp = await _ws.ModificarUsuarioAsync(
                    modelo.Identificacion,
                    modelo.Nombre,
                    modelo.PrimerApellido,
                    modelo.SegundoApellido,
                    modelo.Correo,
                    null,
                    null,
                    modelo.Estado
                );

                var result = resp.Body.ModificarUsuarioResult;

                if (result.Resultado)
                {
                    TempData["Mensaje"] = "Usuario actualizado correctamente.";
                    return RedirectToAction("Index");
                }

                ModelState.AddModelError("", result.Mensaje);
            }
            catch (System.Exception ex)
            {
                ModelState.AddModelError("", "Error al actualizar usuario: " + ex.Message);
            }

            return View("Editar", modelo);
        }


        // ============================================================
        // CAMBIAR ESTADO
        // ============================================================
        public async Task<IActionResult> CambiarEstado(string identificacion, string nuevoEstado)
        {
            try
            {
                var resp = await _ws.CambiarEstadoUsuarioAsync(identificacion, nuevoEstado);
                TempData["Mensaje"] = resp.Body.CambiarEstadoUsuarioResult.Mensaje;
            }
            catch (System.Exception ex)
            {
                TempData["Mensaje"] = "Error al cambiar estado: " + ex.Message;
            }

            return RedirectToAction("Index");
        }
    }
}
