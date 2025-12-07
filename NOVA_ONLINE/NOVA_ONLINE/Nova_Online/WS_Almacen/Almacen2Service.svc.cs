using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Net.Sockets;
using System.Text;

namespace WS_Almacen
{
    public class Almacen2Service : IAlmacen2Service
    {
        // ============================================================
        // =========== MANTENER PROVEEDOR (AGREGAR/MODIFICAR) ========== 
        // ============================================================
        public MantenerProveedorResponse MantenerProveedor(MantenerProveedorRequest req)
        {
            try
            {
                if (req == null)
                    return Fail("Solicitud nula.");

                // 1) MAPEAR TIPO
                string tipo = MapTipo(req.TipoTransaccion);

                // 2) NORMALIZAR CAMPOS
                string cedula = SoloNumeros(req.CedulaJuridica);
                if (cedula == null || cedula.Length != 10)
                    return Fail("La cédula jurídica debe tener 10 dígitos.");

                string empresa = (req.NombreEmpresa ?? "").Trim();
                string contacto = (req.NombreContacto ?? "").Trim();
                string telefono = SoloNumeros(req.Telefono ?? "");
                string correo = (req.Correo ?? "").Trim();
                string estado = MapEstado(req.Estado);

                // 3) ARMAR TRAMA PLANA
                string trama = string.Join(";", new[]
                {
                    tipo, cedula, empresa, contacto, telefono, correo, estado
                });

                // 4) DATOS DEL SOCKET
                string host = ConfigurationManager.AppSettings["Almacen2Host"] ?? "127.0.0.1";
                int port = 5001;
                int.TryParse(ConfigurationManager.AppSettings["Almacen2Port"], out port);

                string respuestaJava = EnviarTramaPlano(trama, host, port);

                // 5) INTERPRETAR RESPUESTA
                bool ok =
                    respuestaJava.StartsWith("EXITOSO", StringComparison.OrdinalIgnoreCase) ||
                    respuestaJava.Contains("\"resultado\":true");

                return new MantenerProveedorResponse
                {
                    Resultado = ok,
                    Mensaje = respuestaJava
                };
            }
            catch (Exception ex)
            {
                return Fail("Error en MantenerProveedor: " + ex.Message);
            }
        }

        // ============================================================
        // ===================== LISTAR PROVEEDORES ===================
        // ============================================================
        public List<ProveedorDTO> ListarProveedores()
        {
            var lista = new List<ProveedorDTO>();

            try
            {
                string host = ConfigurationManager.AppSettings["Almacen2Host"] ?? "127.0.0.1";
                int port = 5001;
                int.TryParse(ConfigurationManager.AppSettings["Almacen2Port"], out port);

                string trama = "LISTAR;PROVEEDORES";
                string respuesta = EnviarTramaPlano(trama, host, port).Trim();

                if (respuesta.StartsWith("OK|"))
                    respuesta = respuesta.Substring(3); // quitar OK|

                if (respuesta == "SIN_DATOS")
                    return lista;

                // cada proveedor separado por "#"
                var filas = respuesta.Split('#');

                foreach (var fila in filas)
                {
                    var partes = fila.Split(';');
                    if (partes.Length != 6) continue;

                    lista.Add(new ProveedorDTO
                    {
                        CedulaJuridica = partes[0],
                        NombreEmpresa = partes[1],
                        NombreContacto = partes[2],
                        Telefono = partes[3],
                        Correo = partes[4],
                        Estado = partes[5]
                    });
                }
            }
            catch
            {
                // devolver lo que se pueda
            }

            return lista;
        }



        // ============================================================
        // ========= MÉTODO DE ENVÍO POR SOCKET EN TEXTO PLANO ========
        // ============================================================
        private string EnviarTramaPlano(string trama, string host, int port)
        {
            using (var tcp = new TcpClient())
            {
                tcp.SendTimeout = 5000;
                tcp.ReceiveTimeout = 5000;

                tcp.Connect(host, port);

                using (var stream = tcp.GetStream())
                {
                    // ENVIAR UTF-8 (SIN CIFRAR)
                    byte[] bytes = Encoding.UTF8.GetBytes(trama);
                    stream.Write(bytes, 0, bytes.Length);
                    stream.Flush();

                    // Avisar fin
                    tcp.Client.Shutdown(SocketShutdown.Send);

                    // LEER RESPUESTA
                    using (var ms = new MemoryStream())
                    {
                        byte[] buf = new byte[2048];
                        int n;
                        while ((n = stream.Read(buf, 0, buf.Length)) > 0)
                            ms.Write(buf, 0, n);

                        return Encoding.UTF8.GetString(ms.ToArray()).Trim();
                    }
                }
            }
        }


        // ============================================================
        // ========================== HELPERS ==========================
        // ============================================================

        private static string MapTipo(string tipo)
        {
            if (string.IsNullOrWhiteSpace(tipo))
                return "3"; // insertar

            tipo = tipo.Trim().ToUpperInvariant();

            // AGREGAR
            if (tipo == "1" || tipo.StartsWith("AGREGAR"))
                return "3"; // insertar

            // MODIFICAR
            if (tipo == "2" || tipo.StartsWith("MODIFICAR"))
                return "4"; // modificar

            // INACTIVAR / ELIMINAR
            if (tipo == "3" || tipo.StartsWith("ELIMINAR") || tipo.StartsWith("INACTIVAR"))
                return "5"; // inactivar

            return "3";
        }


        private static string SoloNumeros(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            var sb = new StringBuilder();

            foreach (char c in s)
                if (char.IsDigit(c))
                    sb.Append(c);

            return sb.ToString();
        }

        private static string MapEstado(string e)
        {
            if (string.IsNullOrWhiteSpace(e)) return "2"; // inactivo

            e = e.Trim().ToUpperInvariant();

            if (e == "1" || e.StartsWith("A")) return "1";
            if (e == "2" || e.StartsWith("I")) return "2";

            return "2";
        }

        private static MantenerProveedorResponse Fail(string msg)
            => new MantenerProveedorResponse { Resultado = false, Mensaje = msg };
    }
}
