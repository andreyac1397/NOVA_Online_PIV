using System;
using System.Collections.Generic;
using System.Globalization;
using NovaOnline_Admin_Web.Models.Compras;


namespace WebNovaOnline.Validaciones
{
    public static class ComprasValidador
    {
        // =============================================================
        //  VALIDAR NUEVA COMPRA
        // =============================================================
        public static List<string> ValidarNuevaCompra(CompraModel compra)
        {
            var errores = new List<string>();

            if (compra == null)
            {
                errores.Add("Los datos de la compra están vacíos.");
                return errores;
            }

            // ============================
            //  Número de ingreso
            // ============================
            if (string.IsNullOrWhiteSpace(compra.NumeroIngreso))
            {
                errores.Add("El número de ingreso es obligatorio.");
            }
            else
            {
                string limpio = LimpiarSoloNumeros(compra.NumeroIngreso);

                if (limpio.Length != 10)
                    errores.Add("El número de ingreso debe tener exactamente 10 dígitos.");

                if (!long.TryParse(limpio, out _))
                    errores.Add("El número de ingreso debe contener solo números.");
            }




            // ============================
            //  Fecha (dd/MM/yyyy)
            // ============================
            if (string.IsNullOrWhiteSpace(compra.FechaCompra))
            {
                errores.Add("La fecha de compra es obligatoria.");
            }
            else
            {
                if (!DateTime.TryParseExact(
                        compra.FechaCompra,
                        "dd/MM/yyyy",
                        CultureInfo.InvariantCulture,
                        DateTimeStyles.None,
                        out DateTime fecha))
                {
                    errores.Add("La fecha debe tener el formato dd/MM/yyyy.");
                }
                else
                {
                    if (fecha > DateTime.Now)
                        errores.Add("La fecha de compra no puede ser futura.");
                }
            }

            // ============================
            //  Cédula jurídica
            // ============================
            if (string.IsNullOrWhiteSpace(compra.CedulaJuridica))
            {
                errores.Add("La cédula jurídica es obligatoria.");
            }
            else
            {
                if (!long.TryParse(compra.CedulaJuridica, out long _))
                    errores.Add("La cédula jurídica debe contener solo números.");

                if (compra.CedulaJuridica.Length < 9 || compra.CedulaJuridica.Length > 12)
                    errores.Add("La cédula jurídica debe tener entre 9 y 12 dígitos.");
            }

            // ============================
            //  Código de producto
            // ============================
            if (string.IsNullOrWhiteSpace(compra.CodigoProducto))
            {
                errores.Add("El código del producto es obligatorio.");
            }
            else
            {
                string limpio = LimpiarSoloNumeros(compra.CodigoProducto);

                if (limpio.Length != 10)
                    errores.Add("El código de producto debe tener exactamente 10 dígitos.");

                if (!long.TryParse(limpio, out long _))
                    errores.Add("El código de producto debe ser numérico.");
            }

            // ============================
            //  Cantidad
            // ============================
            if (string.IsNullOrWhiteSpace(compra.Cantidad))
            {
                errores.Add("La cantidad es obligatoria.");
            }
            else if (!int.TryParse(compra.Cantidad, out int c))
            {
                errores.Add("La cantidad debe ser un número entero.");
            }
            else if (c <= 0)
            {
                errores.Add("La cantidad debe ser mayor que cero.");
            }

            return errores;
        }

        // =============================================================
        //  Conversión de fecha (dd/MM/yyyy) → YYYYMMDD
        //  Usado para enviar la trama al servidor Java
        // =============================================================
        public static string ConvertirFechaAFormatoJava(string fechaOriginal)
        {
            if (DateTime.TryParseExact(fechaOriginal, "dd/MM/yyyy",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime fecha))
            {
                return fecha.ToString("yyyyMMdd");
            }

            return "";
        }

        // =============================================================
        //  Quitar caracteres no numéricos
        // =============================================================
        public static string LimpiarSoloNumeros(string valor)
        {
            if (string.IsNullOrWhiteSpace(valor))
                return "";

            var sb = new System.Text.StringBuilder();

            foreach (char c in valor)
            {
                if (char.IsDigit(c))
                    sb.Append(c);
            }

            return sb.ToString();
        }
    }
}
