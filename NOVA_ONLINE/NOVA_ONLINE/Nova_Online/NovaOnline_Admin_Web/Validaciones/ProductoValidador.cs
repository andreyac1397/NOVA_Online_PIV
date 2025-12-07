using NovaOnline_Admin_Web.Models.Productos;
using System.Collections.Generic;
using System.Linq;
using RefAlmacen;


namespace NovaOnline_Admin_Web.Validaciones
{
    public static class ProductoValidador
    {
        // ===========================================
        // VALIDAR NUEVO PRODUCTO
        // ===========================================
        public static List<string> ValidarNuevo(
            ProductoViewModel vm,
            ProductoListadoItem[] listaProductos)
        {
            var errores = new List<string>();

            // 1) Tamaños máximos
            if (string.IsNullOrWhiteSpace(vm.Codigo) || vm.Codigo.Length > 10)
                errores.Add("El código debe tener máximo 10 caracteres.");

            if (string.IsNullOrWhiteSpace(vm.Nombre) || vm.Nombre.Length > 90)
                errores.Add("El nombre debe tener máximo 90 caracteres.");

            // 2) Campos requeridos
            if (string.IsNullOrWhiteSpace(vm.Codigo))
                errores.Add("El código es obligatorio.");

            if (string.IsNullOrWhiteSpace(vm.Nombre))
                errores.Add("El nombre es obligatorio.");

            // 3) Precio válido
            if (vm.Precio < 0)
                errores.Add("El precio no puede ser negativo.");

            // Más de 2 decimales
            if (decimal.Round(vm.Precio, 2) != vm.Precio)
                errores.Add("El precio solo puede tener 2 decimales.");

            // 4) Duplicados
            if (listaProductos != null &&
                listaProductos.Any(p => p.Codigo == vm.Codigo))
            {
                errores.Add($"Ya existe un producto con el código {vm.Codigo}.");
            }

            return errores;
        }


        // ===========================================
        // VALIDAR MODIFICACIÓN
        // ===========================================
        public static List<string> ValidarModificar(
            ProductoViewModel vm,
            ProductoListadoItem[] listaProductos)
        {
            var errores = new List<string>();

            // 1) Regla: el producto debe existir
            if (listaProductos == null ||
                !listaProductos.Any(p => p.Codigo == vm.Codigo))
            {
                errores.Add("El producto que intenta modificar no existe.");
                return errores;
            }

            // 2) Tamaños
            if (string.IsNullOrWhiteSpace(vm.Nombre) || vm.Nombre.Length > 90)
                errores.Add("El nombre debe tener máximo 90 caracteres.");

            // 3) Precio válido
            if (vm.Precio < 0)
                errores.Add("El precio no puede ser negativo.");

            if (decimal.Round(vm.Precio, 2) != vm.Precio)
                errores.Add("El precio solo puede tener 2 decimales.");

            return errores;
        }
    }
}
