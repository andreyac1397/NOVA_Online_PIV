// ClientesWS/Almacen3Client.cs
using System;
using System.Linq;
using System.ServiceModel;
using Nova_Online.RefAlmacen3; // La Service Reference debe llamarse RefAlmacen3

namespace Nova_Online.ClientesWS
{
    /// <summary>
    /// Cliente wrapper para WS3 (Contrato de UN producto).
    /// Usa ChannelFactory<ICompras> para no depender del nombre del *Client* generado.
    /// </summary>
    public class Almacen3Client
    {
        private readonly string _serviceUrl;

        /// <param name="serviceUrl">URL del .svc (ej: "http://localhost:56740/ServicioCompras.svc")</param>
        public Almacen3Client(string serviceUrl = "http://localhost:56740/ServicioCompras.svc")
        {
            _serviceUrl = serviceUrl;
        }

        public StandardResponse RegistrarCompra(
            string numeroIngreso,
            DateTime fechaCompra,
            string cedulaJuridica,
            string codigoProducto,
            int cantidad)
        {
            // --- Validaciones mínimas ---
            if (string.IsNullOrWhiteSpace(numeroIngreso) || numeroIngreso.Length != 10 || !numeroIngreso.All(char.IsDigit))
                return Error("Número de ingreso inválido (10 dígitos).");

            if (fechaCompra.Date > DateTime.Now.Date)
                return Error("La fecha no puede ser futura.");

            if (string.IsNullOrWhiteSpace(cedulaJuridica) || cedulaJuridica.Length != 10 || !cedulaJuridica.All(char.IsDigit))
                return Error("Cédula Jurídica inválida (10 dígitos).");

            if (!int.TryParse(codigoProducto, out _) || cantidad <= 0)
                return Error("Código/Cantidad inválidos.");

            var req = new CompraRequest
            {
                NumeroIngreso = numeroIngreso,
                FechaCompra = fechaCompra.ToString("yyyyMMdd"),
                CedulaJuridica = cedulaJuridica,
                CodigoProducto = codigoProducto,
                Cantidad = cantidad
            };

            // ---- ChannelFactory evitando nombres de Client generados ----
            // Si es HTTPS, usa BasicHttpsBinding.
            var binding = new BasicHttpBinding { MaxReceivedMessageSize = 65536 };
            var endpoint = new EndpointAddress(_serviceUrl);

            ChannelFactory<ICompras> factory = null;
            ICompras channel = null;

            try
            {
                factory = new ChannelFactory<ICompras>(binding, endpoint);
                channel = factory.CreateChannel();

                var resp = channel.RegistrarCompra(req);

                // Cerrar el canal correctamente
                var clientChannel = (IClientChannel)channel;
                if (clientChannel.State == CommunicationState.Faulted)
                    clientChannel.Abort();
                else
                    clientChannel.Close();

                factory.Close();
                return resp ?? Error("Respuesta nula del servicio.");
            }
            catch (TimeoutException ex)
            {
                SafeAbort(channel, factory);
                return Error("Timeout al contactar el servicio: " + ex.Message);
            }
            catch (CommunicationException ex)
            {
                SafeAbort(channel, factory);
                return Error("Error de comunicación con el servicio: " + ex.Message);
            }
            catch (Exception ex)
            {
                SafeAbort(channel, factory);
                return Error("Error inesperado al invocar el servicio: " + ex.Message);
            }
        }

        private static void SafeAbort(ICompras channel, ChannelFactory<ICompras> factory)
        {
            try { (channel as IClientChannel)?.Abort(); } catch { }
            try { factory?.Abort(); } catch { }
        }

        private static StandardResponse Error(string msg) =>
            new StandardResponse
            {
                Resultado = false,
                Mensaje = msg,
                FechaRespuesta = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            };
    }
}
