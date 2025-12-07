using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Net.Sockets;
using System.Text;

namespace WS_Almacen
{
    public class AlmacenService : IAlmacenService
    {
        // ============================================================
        // 1) INSERTAR / MODIFICAR / BORRAR  (TEXTO PLANO A JAVA)
        // ============================================================
        public MantenerProductoResponse MantenerProducto(MantenerProductoRequest req)
        {
            try
            {
                char tipo = '1'; // INGRESO por defecto

                if (!string.IsNullOrEmpty(req.TipoTransaccion))
                {
                    string t = req.TipoTransaccion.Trim().ToUpperInvariant();

                    if (t == "MODIFICAR" || t == "MODIFICACIÓN")
                        tipo = '2';
                    else if (t == "BORRAR" || t == "ELIMINAR")
                        tipo = '3';
                }

                // Armar campos fijos
                string cod10 = PadCodigo10(req.NumeroProducto);
                string nom90 = PadNombre90(req.NombreProducto);
                string pre08 = FormateaPrecio8(req.Precio);

                // TRAMA CRUD 109 bytes total: 1 (tipo) + 10 + 90 + 8
                string trama = tipo + cod10 + nom90 + pre08;

                string host = ConfigurationManager.AppSettings["AlmacenHost"] ?? "127.0.0.1";
                int port;
                if (!int.TryParse(ConfigurationManager.AppSettings["AlmacenPort"], out port))
                    port = 5000;

                // ENVÍO EN TEXTO PLANO
                string resp = EnviarTramaPlano(trama, host, port);

                bool ok = resp.StartsWith("EXITOSO", StringComparison.OrdinalIgnoreCase);

                return new MantenerProductoResponse
                {
                    Resultado = ok,
                    Mensaje = resp
                };
            }
            catch (Exception ex)
            {
                return new MantenerProductoResponse
                {
                    Resultado = false,
                    Mensaje = "ERROR: " + ex.Message
                };
            }
        }

        // ============================================================
        // 2) LISTAR PRODUCTOS  (TEXTO PLANO A JAVA)
        // ============================================================
        public ProductoListadoItem[] ListarProductos()
        {
            try
            {
                string host = ConfigurationManager.AppSettings["AlmacenHost"] ?? "127.0.0.1";
                int port;
                if (!int.TryParse(ConfigurationManager.AppSettings["AlmacenPort"], out port))
                    port = 5000;

                // LISTAR: se envía solo "L"
                string resp = EnviarTramaPlano("L", host, port);

                // Esperamos algo como: OK;cod|nom|precio|existencia;cod2|nom2|...
                if (!resp.StartsWith("OK;"))
                    throw new Exception("Error desde Java: " + resp);

                // Quitar el "OK;"
                string datos = resp.Substring(3);

                // FILAS: separadas por ';'
                string[] filas = datos.Split(';');
                List<ProductoListadoItem> lista = new List<ProductoListadoItem>();

                foreach (string fila in filas)
                {
                    if (string.IsNullOrWhiteSpace(fila))
                        continue;

                    // COLUMNAS: separadas por '|'
                    string[] col = fila.Split('|');
                    if (col.Length < 4)
                        continue;

                    lista.Add(new ProductoListadoItem
                    {
                        Codigo = col[0],
                        Nombre = col[1],
                        Precio = decimal.Parse(col[2], CultureInfo.InvariantCulture),
                        Existencia = int.Parse(col[3])
                    });
                }

                return lista.ToArray();
            }
            catch (Exception ex)
            {
                throw new Exception("Error al listar productos: " + ex.Message, ex);
            }
        }

        // ============================================================
        // 3) ENVÍO DE TRAMA EN TEXTO PLANO (CRUD + LISTAR)
        // ============================================================
        private string EnviarTramaPlano(string trama, string host, int port)
        {
            using (TcpClient tcp = new TcpClient())
            {
                tcp.SendTimeout = 5000;
                tcp.ReceiveTimeout = 5000;
                tcp.Connect(host, port);

                using (NetworkStream stream = tcp.GetStream())
                {
                    // ENVIAR TEXTO PLANO
                    byte[] bytes = Encoding.UTF8.GetBytes(trama);
                    stream.Write(bytes, 0, bytes.Length);
                    stream.Flush();

                    // Avisar que ya no mandamos más datos
                    tcp.Client.Shutdown(SocketShutdown.Send);

                    // LEER RESPUESTA EN TEXTO PLANO
                    using (MemoryStream ms = new MemoryStream())
                    {
                        byte[] buffer = new byte[4096];
                        int read;

                        while ((read = stream.Read(buffer, 0, buffer.Length)) > 0)
                        {
                            ms.Write(buffer, 0, read);
                        }

                        return Encoding.UTF8.GetString(ms.ToArray()).Trim();
                    }
                }
            }
        }

        // ============================================================
        // 4) HELPERS DE FORMATO
        // ============================================================
        private static string PadCodigo10(string codigo)
        {
            if (string.IsNullOrEmpty(codigo))
                codigo = "";

            bool soloDigitos = true;
            foreach (char c in codigo)
            {
                if (!char.IsDigit(c))
                {
                    soloDigitos = false;
                    break;
                }
            }

            if (soloDigitos)
            {
                if (codigo.Length > 10)
                    codigo = codigo.Substring(codigo.Length - 10);

                return codigo.PadLeft(10, '0');
            }

            if (codigo.Length > 10)
                return codigo.Substring(0, 10);

            return codigo.PadRight(10, ' ');
        }

        private static string PadNombre90(string nombre)
        {
            if (string.IsNullOrEmpty(nombre)) nombre = "";
            if (nombre.Length > 90)
                return nombre.Substring(0, 90);

            return nombre.PadRight(90, ' ');
        }

        private static string FormateaPrecio8(decimal precio)
        {
            decimal centsDec = decimal.Round(precio * 100m, 0, MidpointRounding.AwayFromZero);
            long cents = (long)centsDec;

            if (cents < 0) cents = 0;

            string s = cents.ToString("00000000", CultureInfo.InvariantCulture);

            if (s.Length > 8)
                s = s.Substring(s.Length - 8);

            return s;
        }
    }
}
