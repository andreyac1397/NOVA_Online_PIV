using Microsoft.AspNetCore.Mvc;
using NovaOnline_Admin_Web.Models.Compras;
using NovaOnline_Admin_Web.Validaciones;
using RefCompras;   // Tu referencia WCF correcta
using System.Linq;
using System.Threading.Tasks;
using WebNovaOnline.Validaciones;

namespace NovaOnline_Admin_Web.Controllers
{
    public class ComprasController : Controller
    {
        // 🟢 Cliente WCF correcto (el que realmente existe)
        private readonly ComprasClient _ws = new ComprasClient();

        // ============================================================
        // LISTAR COMPRAS
        // ============================================================
        public async Task<IActionResult> Index(string filtro = "", string orden = "")
        {
            var vm = new CompraListadoViewModel();
            vm.Filtro = filtro;
            vm.Orden = orden;
            vm.Lista = new System.Collections.Generic.List<CompraItem>();

            try
            {
                // 🟢 WCF devuelve StandardResponse, NO una lista
                StandardResponse respuesta = await _ws.ListarComprasAsync();

                if (respuesta != null && !string.IsNullOrWhiteSpace(respuesta.Mensaje))
                {
                    if (respuesta.Mensaje.StartsWith("OK|"))
                    {
                        string datos = respuesta.Mensaje.Substring(3);
                        string[] filas = datos.Split('#');

                        foreach (var fila in filas)
                        {
                            var p = fila.Split(';');
                            if (p.Length >= 4)
                            {
                                vm.Lista.Add(new CompraItem
                                {
                                    NumeroIngreso = p[0],
                                    FechaCompra = p[1],
                                    CedulaJuridica = p[2],
                                    NombreEmpresa = p[3]
                                });
                            }
                        }
                    }
                }

                // ============================
                // ORDENAMIENTO
                // ============================
                if (orden == "empresa")
                    vm.Lista = vm.Lista.OrderBy(c => c.NombreEmpresa).ToList();

                else if (orden == "fecha")
                    vm.Lista = vm.Lista.OrderByDescending(c => c.FechaCompra).ToList();

                else if (orden == "numero")
                    vm.Lista = vm.Lista.OrderBy(c => c.NumeroIngreso).ToList();

                // ============================
                // FILTRO
                // ============================
                if (!string.IsNullOrWhiteSpace(filtro))
                {
                    vm.Lista = vm.Lista.Where(c =>
                        c.NombreEmpresa.Contains(filtro, System.StringComparison.OrdinalIgnoreCase) ||
                        c.CedulaJuridica.Contains(filtro) ||
                        c.NumeroIngreso.Contains(filtro)
                    ).ToList();
                }

                vm.Mensaje = TempData["Mensaje"]?.ToString();
            }
            catch (System.Exception ex)
            {
                vm.Mensaje = "Error al listar compras: " + ex.Message;
            }

            return View(vm);
        }

        // ============================================================
        // GET: NUEVA COMPRA
        // ============================================================
        public IActionResult Nuevo()
        {
            return View();
        }

        // ============================================================
        // POST: NUEVA COMPRA
        // ============================================================

        [HttpPost]
        public async Task<IActionResult> Nuevo(CompraModel compra)
        {
            var errores = ComprasValidador.ValidarNuevaCompra(compra);

            // ============================
            // LIMPIEZA DE CAMPOS
            // ============================
            string cedula = ComprasValidador.LimpiarSoloNumeros(compra.CedulaJuridica);
            string codigoProd = ComprasValidador.LimpiarSoloNumeros(compra.CodigoProducto).PadLeft(10, '0');

            // ============================
            // VALIDAR CANTIDAD
            // ============================
            if (!int.TryParse(compra.Cantidad, out int cantidad))
                errores.Add("La cantidad debe ser un número entero válido.");

            // =========================================================================
            //  VALIDACIÓN REAL: PROVEEDOR EXISTE (RefAlmacen2)
            // =========================================================================
            var wsProv = new RefAlmacen2.Almacen2ServiceClient();
            var listaProv = await wsProv.ListarProveedoresAsync();

            bool existeProveedor = listaProv != null &&
                                   listaProv.Any(p => p.CedulaJuridica == cedula);

            if (!existeProveedor)
                errores.Add("No se encontró un proveedor con esa cédula jurídica.");

            // =========================================================================
            //  VALIDACIÓN REAL: PRODUCTO EXISTE (RefAlmacen)
            // =========================================================================
            var wsProd = new RefAlmacen.AlmacenServiceClient();
            var listaProd = await wsProd.ListarProductosAsync();

            bool existeProducto = listaProd != null &&
                                  listaProd.Any(x => x.Codigo == codigoProd);

            if (!existeProducto)
                errores.Add("No se encontró un producto con ese código.");

            // ============================================================
            // VALIDAR QUE EL NÚMERO DE INGRESO NO SE REPITA
            // ============================================================
            StandardResponse respCompras = await _ws.ListarComprasAsync();

            if (respCompras != null && respCompras.Mensaje.StartsWith("OK|"))
            {
                string datos = respCompras.Mensaje.Substring(3);
                string[] filas = datos.Split('#');

                bool numeroDuplicado = filas.Any(f =>
                {
                    var partes = f.Split(';');
                    return partes.Length > 0 && partes[0] == compra.NumeroIngreso;
                });

                if (numeroDuplicado)
                {
                    errores.Add($"El número de ingreso {compra.NumeroIngreso} ya está registrado. Debe ingresar uno distinto.");
                }
            }

            // =========================================================================
            //  Mostrar errores si existen
            // =========================================================================
            if (errores.Count > 0)
            {
                ViewBag.Errores = errores;
                return View(compra);
            }

            // =========================================================================
            //  ENVÍO A JAVA (ya validado)
            // =========================================================================
            string fechaJava = ComprasValidador.ConvertirFechaAFormatoJava(compra.FechaCompra);

            var req = new CompraRequest
            {
                NumeroIngreso = compra.NumeroIngreso,
                FechaCompra = fechaJava,
                CedulaJuridica = cedula,
                CodigoProducto = codigoProd,
                Cantidad = cantidad
            };

            var respuesta = await _ws.RegistrarCompraAsync(req);

            TempData["Mensaje"] = respuesta?.Mensaje ?? "Compra registrada exitosamente.";
            return RedirectToAction("Index");
        }
        // ============================================================
        // DETALLE DE COMPRA
        // ============================================================
        public async Task<IActionResult> Detalle(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return RedirectToAction("Index");

            var vm = new CompraDetalleViewModel();
            vm.Productos = new List<ProductoDetalleItem>();

            try
            {
                // 1️⃣ Llamar al WS para obtener las compras
                StandardResponse resp = await _ws.ListarComprasAsync();

                if (resp == null || !resp.Mensaje.StartsWith("OK|"))
                {
                    TempData["Mensaje"] = "No fue posible obtener la información.";
                    return RedirectToAction("Index");
                }

                // 2️⃣ Buscar la compra específica
                string datos = resp.Mensaje.Substring(3);
                string[] filas = datos.Split('#');

                var compraFila = filas.FirstOrDefault(f => f.Split(';')[0] == id);

                if (compraFila == null)
                {
                    TempData["Mensaje"] = "La compra no existe.";
                    return RedirectToAction("Index");
                }

                var partes = compraFila.Split(';');
                vm.NumeroIngreso = partes[0];
                vm.FechaCompra = partes[1];
                vm.CedulaJuridica = partes[2];
                vm.NombreEmpresa = partes[3];

                // 3️⃣ Llamar WS para obtener detalles
                var detalleResp = await _ws.ObtenerDetalleCompraAsync(id);

                if (detalleResp != null && detalleResp.Mensaje.StartsWith("OK|"))
                {
                    string detalleDatos = detalleResp.Mensaje.Substring(3);
                    string[] detalleFilas = detalleDatos.Split('#');

                    foreach (var fila in detalleFilas)
                    {
                        var d = fila.Split(';');
                        if (d.Length >= 3)
                        {
                            vm.Productos.Add(new ProductoDetalleItem
                            {
                                CodigoProducto = d[0],
                                NombreProducto = d[1],
                                Cantidad = int.Parse(d[2])
                            });
                        }
                    }
                }
            }
            catch (System.Exception ex)
            {
                TempData["Mensaje"] = "Error al cargar detalle: " + ex.Message;
                return RedirectToAction("Index");
            }

            return View(vm);
        }

    }

}
