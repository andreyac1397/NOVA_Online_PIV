using Microsoft.AspNetCore.Mvc;
using RefAlmacen2;
using System.Linq;
using System.Threading.Tasks;
using NovaOnline_Admin_Web.Models.Proveedores;
using NovaOnline_Admin_Web.Validaciones;
using WebNovaOnline.Models.Proveedores;

namespace WebNovaOnline.Controllers
{
    public class ProveedoresController : Controller
    {
        private readonly Almacen2ServiceClient _ws = new Almacen2ServiceClient();

        //listar proveedorees
        public async Task<IActionResult> Index(string filtro, string orden)
        {
            var vm = new ProveedorListadoViewModel();
            vm.Filtro = filtro;

            var listaDto = await _ws.ListarProveedoresAsync();
            var lista = listaDto ?? new ProveedorDTO[0];

            // Mapeo DTO → Model
            vm.Proveedores = lista.Select(p => new ProveedorModel
            {
                CedulaJuridica = p.CedulaJuridica,
                NombreEmpresa = p.NombreEmpresa,
                NombreContacto = p.NombreContacto,
                Telefono = p.Telefono,
                Correo = p.Correo,
                Estado = p.Estado
            }).ToList();

            // -----------------------------------------
            // FILTRO GENERAL
            // -----------------------------------------
            if (!string.IsNullOrWhiteSpace(filtro))
            {
                string f = filtro.ToLower().Trim();

                vm.Proveedores = vm.Proveedores.Where(p =>
                    p.CedulaJuridica.ToLower().Contains(f) ||
                    p.NombreEmpresa.ToLower().Contains(f) ||
                    p.NombreContacto.ToLower().Contains(f) ||
                    p.Telefono.ToLower().Contains(f) ||
                    p.Correo.ToLower().Contains(f) ||
                    p.Estado.ToLower().Contains(f)
                ).ToList();
            }

            // -----------------------------------------
            // ORDENAMIENTO (VERSION CORRECTA)
            // -----------------------------------------
            if (!string.IsNullOrWhiteSpace(orden))
            {
                if (orden == "nombre_asc")
                    vm.Proveedores = vm.Proveedores.OrderBy(p => p.NombreEmpresa).ToList();

                else if (orden == "nombre_desc")
                    vm.Proveedores = vm.Proveedores.OrderByDescending(p => p.NombreEmpresa).ToList();
            }

            vm.OrdenActual = orden;

            return View(vm);
        }



        //cambiar estado
        [HttpPost]
        public async Task<IActionResult> CambiarEstado(string CedulaJuridica)
        {
            if (string.IsNullOrWhiteSpace(CedulaJuridica))
            {
                TempData["Mensaje"] = "No se recibió la cédula del proveedor.";
                return RedirectToAction("Index");
            }

            try
            {
                // 1. OBTENER LISTA Y BUSCAR MANUALMENTE
                var lista = await _ws.ListarProveedoresAsync();
                var proveedor = lista?.FirstOrDefault(p => p.CedulaJuridica == CedulaJuridica);

                if (proveedor == null)
                {
                    TempData["Mensaje"] = "Proveedor no encontrado.";
                    return RedirectToAction("Index");
                }

                // 2. ALTERNAR ESTADO
                string nuevoEstado = proveedor.Estado == "1" ? "2" : "1";

                // 3. LLAMAR WS (MODIFICAR)
                var req = new MantenerProveedorRequest
                {
                    TipoTransaccion = "MODIFICAR",
                    CedulaJuridica = proveedor.CedulaJuridica,
                    NombreEmpresa = proveedor.NombreEmpresa,
                    NombreContacto = proveedor.NombreContacto,
                    Telefono = proveedor.Telefono,
                    Correo = proveedor.Correo,
                    Estado = nuevoEstado
                };

                var resp = await _ws.MantenerProveedorAsync(req);

                TempData["Mensaje"] = resp?.Mensaje ?? "Estado actualizado correctamente.";
            }
            catch (Exception ex)
            {
                TempData["Mensaje"] = "Error al cambiar estado: " + ex.Message;
            }

            return RedirectToAction("Index");
        }


        // =============================
        // MAPEO DTO → MODEL
        // =============================
        private List<ProveedorModel> MapearLista(List<ProveedorDTO> listaDto)
        {
            if (listaDto == null) return new List<ProveedorModel>();

            return listaDto.Select(p => new ProveedorModel
            {
                CedulaJuridica = p.CedulaJuridica,
                NombreEmpresa = p.NombreEmpresa,
                NombreContacto = p.NombreContacto,
                Telefono = p.Telefono,
                Correo = p.Correo,
                Estado = p.Estado
            }).ToList();
        }


        // ============================================================
        // NUEVO (GET)
        // ============================================================
        public IActionResult Nuevo()
        {
            var vm = new ProveedorViewModel();
            return View(vm);
        }

        // ============================================================
        // NUEVO (POST)
        // ============================================================
        [HttpPost]
        public async Task<IActionResult> Nuevo(ProveedorViewModel vm)
        {
            var model = vm.Proveedor;

            // Obtener lista para validar duplicados
            var listaDto = await _ws.ListarProveedoresAsync();
            var listaModel = MapearLista(listaDto?.ToList());
            var errores = ProveedorValidador.ValidarNuevo(model, listaModel);

            if (errores.Any())
            {
                vm.Errores = errores;
                return View(vm);
            }

            // WS
            var req = new MantenerProveedorRequest
            {
                TipoTransaccion = "1",
                CedulaJuridica = model.CedulaJuridica,
                NombreEmpresa = model.NombreEmpresa,
                NombreContacto = model.NombreContacto,
                Telefono = model.Telefono,
                Correo = model.Correo,
                Estado = model.Estado
            };

            var r = await _ws.MantenerProveedorAsync(req);

            TempData["Mensaje"] = r.Resultado
                ? "¡Proceso finalizado de forma exitosa!"
                : "Error al realizar el proceso: " + r.Mensaje;

            return RedirectToAction("Index");
        }


        // ============================================================
        // MODIFICAR (GET)
        // ============================================================
        public async Task<IActionResult> Modificar(string id)
        {
            var listaDto = await _ws.ListarProveedoresAsync();
            var p = listaDto.FirstOrDefault(x => x.CedulaJuridica == id);

            if (p == null)
                return RedirectToAction("Index");

            var vm = new ProveedorViewModel
            {
                Proveedor = new ProveedorModel
                {
                    CedulaJuridica = p.CedulaJuridica,
                    NombreEmpresa = p.NombreEmpresa,
                    NombreContacto = p.NombreContacto,
                    Telefono = p.Telefono,
                    Correo = p.Correo,
                    Estado = p.Estado
                }
            };

            return View(vm);
        }

        // ============================================================
        // MODIFICAR (POST)
        // ============================================================
        [HttpPost]
        public async Task<IActionResult> Modificar(ProveedorViewModel vm)
        {
            var model = vm.Proveedor; // EXTRAER EL PROVEEDOR

            // Traer lista
            var listaDto = await _ws.ListarProveedoresAsync();
            var listaModel = MapearLista(listaDto?.ToList());

            // Validar
            var errores = ProveedorValidador.ValidarModificar(model, listaModel);

            if (errores.Any())
            {
                vm.Errores = errores;
                return View(vm);
            }

            // Preparar request
            var req = new MantenerProveedorRequest
            {
                TipoTransaccion = "2", // MODIFICAR
                CedulaJuridica = model.CedulaJuridica,
                NombreEmpresa = model.NombreEmpresa,
                NombreContacto = model.NombreContacto,
                Telefono = model.Telefono,
                Correo = model.Correo,
                Estado = model.Estado
            };

            var r = await _ws.MantenerProveedorAsync(req);

            TempData["Mensaje"] = r.Resultado
                ? "¡Modificación finalizada de forma exitosa!"
                : "Error al realizar el proceso: " + r.Mensaje;

            return RedirectToAction("Index");
        }

    }
}
