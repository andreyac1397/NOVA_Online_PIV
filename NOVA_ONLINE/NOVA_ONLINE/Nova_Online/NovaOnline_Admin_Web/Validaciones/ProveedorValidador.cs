using System.Collections.Generic;
using System.Linq;
using NovaOnline_Admin_Web.Models.Proveedores;
using WebNovaOnline.Models.Proveedores;

namespace NovaOnline_Admin_Web.Validaciones
{
    public static class ProveedorValidador
    {
        // ========================================================
        // VALIDAR NUEVO PROVEEDOR
        // ========================================================
        public static List<string> ValidarNuevo(ProveedorModel vm, List<ProveedorModel> lista)
        {
            var errores = new List<string>();

            // ----- Campos requeridos -----
            if (string.IsNullOrWhiteSpace(vm.CedulaJuridica))
                errores.Add("La cédula jurídica es obligatoria.");

            if (string.IsNullOrWhiteSpace(vm.NombreEmpresa))
                errores.Add("El nombre de la empresa es obligatorio.");

            if (string.IsNullOrWhiteSpace(vm.NombreContacto))
                errores.Add("El nombre del contacto es obligatorio.");

            if (string.IsNullOrWhiteSpace(vm.Telefono))
                errores.Add("El teléfono es obligatorio.");

            if (string.IsNullOrWhiteSpace(vm.Correo))
                errores.Add("El correo es obligatorio.");

            // ----- Tamaños máximos -----
            if (!string.IsNullOrWhiteSpace(vm.CedulaJuridica) && vm.CedulaJuridica.Length != 10)
                errores.Add("La cédula jurídica debe tener exactamente 10 dígitos.");

            if (!string.IsNullOrWhiteSpace(vm.NombreEmpresa) && vm.NombreEmpresa.Length > 90)
                errores.Add("El nombre de la empresa debe tener máximo 90 caracteres.");

            if (!string.IsNullOrWhiteSpace(vm.NombreContacto) && vm.NombreContacto.Length > 90)
                errores.Add("El nombre del contacto debe tener máximo 90 caracteres.");

            if (!string.IsNullOrWhiteSpace(vm.Telefono) && vm.Telefono.Length > 20)
                errores.Add("El teléfono debe tener máximo 20 caracteres.");

            if (!string.IsNullOrWhiteSpace(vm.Correo) && vm.Correo.Length > 90)
                errores.Add("El correo electrónico debe tener máximo 90 caracteres.");

            // ----- Validación de duplicados -----
            if (lista != null && lista.Any(p => p.CedulaJuridica == vm.CedulaJuridica))
                errores.Add($"Ya existe un proveedor con la cédula jurídica {vm.CedulaJuridica}.");

            return errores;
        }


        // ========================================================
        // VALIDAR MODIFICAR
        // ========================================================
        public static List<string> ValidarModificar(ProveedorModel vm, List<ProveedorModel> lista)
        {
            var errores = new List<string>();

            if (vm == null)
            {
                errores.Add("No se recibieron datos del proveedor.");
                return errores;
            }

            lista = lista ?? new List<ProveedorModel>();

            // Normalizar cédula para comparar (por si hay espacios)
            string cedulaVm = (vm.CedulaJuridica ?? string.Empty).Trim();

            // 1) Validar existencia
            var actual = lista.FirstOrDefault(p =>
                (p.CedulaJuridica ?? string.Empty).Trim() == cedulaVm);

            if (actual == null)
            {
                errores.Add("El proveedor que intenta modificar no existe.");
                return errores;
            }

            // 2) Validaciones básicas
            if (string.IsNullOrWhiteSpace(vm.NombreEmpresa))
                errores.Add("El nombre de la empresa es obligatorio.");

            if (string.IsNullOrWhiteSpace(vm.NombreContacto))
                errores.Add("El nombre del contacto es obligatorio.");

            if (string.IsNullOrWhiteSpace(vm.Telefono))
                errores.Add("El teléfono es obligatorio.");

            if (string.IsNullOrWhiteSpace(vm.Correo))
                errores.Add("El correo electrónico es obligatorio.");

            // Tamaños
            if (!string.IsNullOrWhiteSpace(vm.NombreEmpresa) && vm.NombreEmpresa.Length > 90)
                errores.Add("El nombre de la empresa debe tener máximo 90 caracteres.");

            if (!string.IsNullOrWhiteSpace(vm.NombreContacto) && vm.NombreContacto.Length > 90)
                errores.Add("El nombre del contacto debe tener máximo 90 caracteres.");

            if (!string.IsNullOrWhiteSpace(vm.Telefono) && vm.Telefono.Length > 20)
                errores.Add("El teléfono debe tener máximo 20 caracteres.");

            if (!string.IsNullOrWhiteSpace(vm.Correo) && vm.Correo.Length > 90)
                errores.Add("El correo debe tener máximo 90 caracteres.");

            if (errores.Any())
                return errores;

            // ================================
            // 3) VALIDAR DUPLICADOS SOLO SI CAMBIÓ
            // ================================

            // Preparamos lista de "otros" proveedores (excluyendo el mismo)
            var otros = lista.Where(p =>
                !string.Equals(p.CedulaJuridica?.Trim(), cedulaVm, System.StringComparison.OrdinalIgnoreCase)
            ).ToList();

            bool cambioNombre = !string.Equals(
                vm.NombreEmpresa?.Trim(),
                actual.NombreEmpresa?.Trim(),
                System.StringComparison.OrdinalIgnoreCase);

            bool cambioCorreo = !string.Equals(
                vm.Correo?.Trim(),
                actual.Correo?.Trim(),
                System.StringComparison.OrdinalIgnoreCase);

            // Si cambió el nombre, validar duplicado
            if (cambioNombre && otros.Any(p =>
                    string.Equals(
                        p.NombreEmpresa?.Trim(),
                        vm.NombreEmpresa?.Trim(),
                        System.StringComparison.OrdinalIgnoreCase)))
            {
                errores.Add("Ya existe un proveedor con ese nombre de empresa.");
            }

            // Si cambió el correo, validar duplicado
            if (cambioCorreo && otros.Any(p =>
                    string.Equals(
                        p.Correo?.Trim(),
                        vm.Correo?.Trim(),
                        System.StringComparison.OrdinalIgnoreCase)))
            {
                errores.Add("Ya existe un proveedor con ese correo.");
            }


            return errores;
        }


    }
}
