using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using WCF_Almacen_3.Modelos;

namespace WCF_Almacen_3
{
    public class ServicioCompras : ICompras
    {
        public StandardResponse RegistrarCompra(CompraRequest request)
        {
            var resp = new StandardResponse
            {
                FechaRespuesta = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            };

            try
            {
                // Normaliza la fecha a yyyyMMdd
                string fecha = (request.FechaCompra ?? "").Trim();
                if (fecha.Contains("-"))
                    fecha = DateTime.Parse(fecha).ToString("yyyyMMdd");

                // ==== TRAMA EN TEXTO PLANO ====
                string trama = $"5;{request.NumeroIngreso};{fecha};{request.CedulaJuridica};{request.CodigoProducto};{request.Cantidad}";
                Console.WriteLine("[WS3] Trama a enviar (texto plano): " + trama);

                byte[] data = Encoding.UTF8.GetBytes(trama);

                // ==== ENVÍO AL SERVIDOR JAVA (ALM3) ====
                using (var tcp = new TcpClient())
                {
                    tcp.ReceiveTimeout = 8000;
                    tcp.SendTimeout = 8000;
                    tcp.Connect("127.0.0.1", 5002);

                    using (var ns = tcp.GetStream())
                    {
                        // Enviar trama (TEXTO)
                        ns.Write(data, 0, data.Length);
                        ns.Flush();

                        // Cerrar el envío para que Java detecte EOF
                        tcp.Client.Shutdown(SocketShutdown.Send);

                        // ==== LEER RESPUESTA (TEXTO) ====
                        using (var ms = new MemoryStream())
                        {
                            byte[] buffer = new byte[4096];
                            int n;

                            while ((n = ns.Read(buffer, 0, buffer.Length)) > 0)
                                ms.Write(buffer, 0, n);

                            string respuestaPlano = Encoding.UTF8.GetString(ms.ToArray());
                            Console.WriteLine("[WS3] Respuesta Java: " + respuestaPlano);

                            resp.Resultado = respuestaPlano.StartsWith("EXITOSO", StringComparison.OrdinalIgnoreCase);
                            resp.Mensaje = respuestaPlano;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                resp.Resultado = false;
                resp.Mensaje = "ERROR al enviar a ALM3: " + ex.Message;
                Console.Error.WriteLine("[WS3] " + ex);
            }

            return resp;
        }
        public StandardResponse ListarCompras()
        {
            var resp = new StandardResponse
            {
                FechaRespuesta = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            };

            try
            {
                // Trama que ALM3 espera para listar compras
                string trama = "LISTAR;COMPRAS";
                Console.WriteLine("[WS3] Trama a enviar (listar): " + trama);

                byte[] data = Encoding.UTF8.GetBytes(trama);

                using (var tcp = new TcpClient())
                {
                    tcp.ReceiveTimeout = 8000;
                    tcp.SendTimeout = 8000;
                    tcp.Connect("127.0.0.1", 5002);

                    using (var ns = tcp.GetStream())
                    {
                        // Enviar solicitud
                        ns.Write(data, 0, data.Length);
                        ns.Flush();
                        tcp.Client.Shutdown(SocketShutdown.Send);

                        // Leer respuesta (texto plano)
                        using (var ms = new MemoryStream())
                        {
                            byte[] buffer = new byte[4096];
                            int n;

                            while ((n = ns.Read(buffer, 0, buffer.Length)) > 0)
                                ms.Write(buffer, 0, n);

                            string respuestaPlano = Encoding.UTF8.GetString(ms.ToArray());
                            Console.WriteLine("[WS3] Respuesta LISTAR Java: " + respuestaPlano);

                            resp.Resultado = respuestaPlano.StartsWith("OK");
                            resp.Mensaje = respuestaPlano;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                resp.Resultado = false;
                resp.Mensaje = "ERROR al consultar ALM3: " + ex.Message;
                Console.Error.WriteLine("[WS3] " + ex);
            }

            return resp;
        }
        public StandardResponse ObtenerDetalleCompra(string numeroIngreso)
        {
            var resp = new StandardResponse
            {
                FechaRespuesta = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            };

            try
            {
                // Trama que ALMACÉN 3 espera
                string trama = $"DETALLE;COMPRA;{numeroIngreso}";
                Console.WriteLine("[WS3] Trama DETALLE enviada: " + trama);

                byte[] data = Encoding.UTF8.GetBytes(trama);

                using (var tcp = new TcpClient())
                {
                    tcp.ReceiveTimeout = 8000;
                    tcp.SendTimeout = 8000;
                    tcp.Connect("127.0.0.1", 5002); // Puerto del servidor de compras

                    using (var ns = tcp.GetStream())
                    {
                        // Enviar solicitud
                        ns.Write(data, 0, data.Length);
                        ns.Flush();
                        tcp.Client.Shutdown(SocketShutdown.Send);

                        // Leer respuesta
                        using (var ms = new MemoryStream())
                        {
                            byte[] buffer = new byte[4096];
                            int read;

                            while ((read = ns.Read(buffer, 0, buffer.Length)) > 0)
                                ms.Write(buffer, 0, read);

                            string respuesta = Encoding.UTF8.GetString(ms.ToArray());
                            Console.WriteLine("[WS3] Respuesta DETALLE Java: " + respuesta);

                            resp.Resultado = respuesta.StartsWith("OK");
                            resp.Mensaje = respuesta;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                resp.Resultado = false;
                resp.Mensaje = "ERROR WS DETALLE: " + ex.Message;
                Console.Error.WriteLine("[WS3] " + ex);
            }

            return resp;
        }


    }

}
