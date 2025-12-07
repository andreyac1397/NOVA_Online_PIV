using Microsoft.AspNetCore.Mvc;
using RefAlmacen;
using System;
using System.Linq;
using System.Threading.Tasks;
using NovaOnline_Admin_Web.Models.Productos;
using NovaOnline_Admin_Web.Validaciones;

namespace WebNovaOnline.Controllers
{
    public class ProductosController : Controller
    {
        private readonly AlmacenServiceClient _ws = new AlmacenServiceClient();

        // ==========================
        // LISTAR PRODUCTOS
        // ==========================
        public async Task<IActionResult> Index(string filtro, string orden)
        {
            var vm = new ProductoListadoViewModel();
            vm.Filtro = filtro;

            try
            {
                var lista = await _ws.ListarProductosAsync();
                var productos = lista ?? Array.Empty<ProductoListadoItem>();

                // FILTRO
                if (!string.IsNullOrWhiteSpace(filtro))
                {
                    filtro = filtro.Trim().ToLower();
                    productos = productos
                        .Where(p =>
                            p.Codigo.ToLower().Contains(filtro) ||
                            p.Nombre.ToLower().Contains(filtro)
                        )
                        .ToArray();
                }

                // ORDENAMIENTO
                switch (orden)
                {
                    case "nombre_asc": productos = productos.OrderBy(p => p.Nombre).ToArray(); break;
                    case "nombre_desc": productos = productos.OrderByDescending(p => p.Nombre).ToArray(); break;
                    case "codigo_asc": productos = productos.OrderBy(p => p.Codigo).ToArray(); break;
                    case "codigo_desc": productos = productos.OrderByDescending(p => p.Codigo).ToArray(); break;
                }

                vm.Productos = productos;
            }
            catch (Exception ex)
            {
                vm.Productos = Array.Empty<ProductoListadoItem>();
                vm.Mensaje = "Error al listar productos: " + ex.Message;
            }
            vm.Mensaje = TempData["Mensaje"]?.ToString();
            return View(vm);
        }

        // ========================================================
        // NUEVO PRODUCTO (GET)
        // ========================================================
        public IActionResult Nuevo()
        {
            return View(new ProductoViewModel());
        }

        // ========================================================
        // GUARDAR NUEVO (POST)
        // ========================================================
        [HttpPost]
        public async Task<IActionResult> GuardarNuevo(ProductoViewModel vm)
        {
            // 1) VALIDACIONES --------------------------------------------
            var lista = await _ws.ListarProductosAsync();
            var validar = ProductoValidador.ValidarNuevo(vm, lista);

            if (validar.Any())
            {
                ViewBag.Errores = validar;
                return View("Nuevo", vm);
            }

            // 2) WS NORMAL ------------------------------------------------
            try
            {
                var req = new MantenerProductoRequest
                {
                    NumeroProducto = vm.Codigo,
                    NombreProducto = vm.Nombre,
                    Precio = vm.Precio,
                    TipoTransaccion = "INGRESO"
                };

                var r = await _ws.MantenerProductoAsync(req);

                if (r.Resultado)

                    TempData["Mensaje"] = "Producto registrado correctamente.";

                else
                    TempData["Mensaje"] = "Error al realizar el proceso: " + r.Mensaje;

                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ViewBag.Errores = new List<string> { "Error al guardar: " + ex.Message };
                return View("Nuevo", vm);

            }
        }

        // ==========================
        // MODIFICAR GET
        // ==========================
        [HttpGet]
        public async Task<IActionResult> Modificar(string id)
        {
            try
            {
                var lista = await _ws.ListarProductosAsync();
                var producto = lista.FirstOrDefault(p => p.Codigo == id);

                if (producto == null)
                    return NotFound();

                var vm = new ProductoViewModel
                {
                    Codigo = producto.Codigo,
                    Nombre = producto.Nombre,
                    Precio = producto.Precio,
                    Existencia = producto.Existencia
                };

                return View(vm);
            }
            catch (Exception ex)
            {
                TempData["Mensaje"] = "Error al cargar producto: " + ex.Message;
                return RedirectToAction("Index");
            }
        }

        // ==========================
        // MODIFICAR POST
        // ==========================
        [HttpPost]
        public async Task<IActionResult> Modificar(ProductoViewModel vm)
        {
            // 1) VALIDAR ---------------------------------------------------
            var lista = await _ws.ListarProductosAsync();
            var validar = ProductoValidador.ValidarModificar(vm, lista);

            if (validar.Any())
            {
                ViewBag.Errores = validar;
                return View(vm);
            }

            // 2) WS NORMAL -------------------------------------------------
            try
            {
                var req = new MantenerProductoRequest
                {
                    NumeroProducto = vm.Codigo,
                    NombreProducto = vm.Nombre,
                    Precio = vm.Precio,
                    TipoTransaccion = "MODIFICAR"
                };

                var r = await _ws.MantenerProductoAsync(req);

                if (r.Resultado)

                    TempData["Mensaje"] = "Producto agregado con éxito.";

                else
                    TempData["Mensaje"] = "Error al realizar el proceso: " + r.Mensaje;
            }
            catch (Exception ex)
            {
                ViewBag.Errores = new List<string> { "Error al modificar producto: " + ex.Message };
                return View(vm);
            }


            return RedirectToAction("Index");
        }

        // ==========================
        // ELIMINAR
        // ==========================
        [HttpPost]
        public async Task<IActionResult> Eliminar(string NumeroProducto)
        {
            try
            {
                var req = new MantenerProductoRequest
                {
                    NumeroProducto = NumeroProducto,
                    TipoTransaccion = "BORRAR",
                    NombreProducto = "ELIMINAR",
                    Precio = 0m
                };

                var r = await _ws.MantenerProductoAsync(req);
                TempData["Mensaje"] = r.Mensaje;
            }
            catch (Exception ex)
            {
                TempData["Mensaje"] = "Error al eliminar producto: " + ex.Message;
            }

            return RedirectToAction("Index");
        }
    }
}
