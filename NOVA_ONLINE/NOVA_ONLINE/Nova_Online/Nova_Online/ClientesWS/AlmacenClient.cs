// Archivo: ClientesWS/AlmacenClient.cs
using System;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using Nova_Online.Modelos;

namespace Nova_Online.ClientesWS
{
    /// <summary>
    /// Base para clientes SOAP 1.1 (text/xml + SOAPAction).
    /// Hace IDisposable si crea internamente el HttpClient.
    /// </summary>
    public abstract class BaseSoapClient : IDisposable
    {
        protected readonly string Url;
        protected readonly HttpClient Http;
        private readonly bool _ownsClient;

        protected BaseSoapClient(string url, HttpClient http = null)
        {
            if (url == null) throw new ArgumentNullException(nameof(url));
            Url = url;

            if (http == null)
            {
                Http = new HttpClient { Timeout = TimeSpan.FromSeconds(20) };
                _ownsClient = true;
            }
            else
            {
                Http = http;
                _ownsClient = false;
            }
        }

        protected async Task<string> SendSoapAsync(string soapAction, string innerBody, string ns, CancellationToken ct)
        {
            // Envelope SOAP 1.1
            string envelope =
@"<?xml version=""1.0"" encoding=""utf-8""?>
<soap:Envelope xmlns:soap=""http://schemas.xmlsoap.org/soap/envelope/"" xmlns:ns=""" + ns + @""">
  <soap:Header/>
  <soap:Body>
" + innerBody + @"
  </soap:Body>
</soap:Envelope>";

            using (var req = new HttpRequestMessage(HttpMethod.Post, Url))
            {
                req.Headers.Add("SOAPAction", soapAction);
                req.Content = new StringContent(envelope, Encoding.UTF8, "text/xml");

                using (var resp = await Http.SendAsync(req, ct).ConfigureAwait(false))
                {
                    // No EnsureSuccessStatusCode para poder leer SOAP Fault (500)
                    var xml = await resp.Content.ReadAsStringAsync().ConfigureAwait(false);
                    return xml;
                }
            }
        }

        public void Dispose()
        {
            if (_ownsClient)
                Http.Dispose();
        }
    }

    /// <summary>
    /// Cliente del WS_ALMACEN1 (mantenimiento de productos).
    /// Usa los modelos: ProductoReq (request) y ResultadoWS (respuesta simple).
    /// </summary>
    public sealed class AlmacenClient : BaseSoapClient
    {
        // Ajusta si cambiaste el namespace en tu servicio
        private const string NS = "http://novaonline/almacen";
        private const string ACTION_MANTENER = NS + "/MantenerProducto";

        public AlmacenClient(string url, HttpClient http = null) : base(url, http) { }

        /// <summary>
        /// Ejecuta AGREGAR / MODIFICAR / BORRAR sobre productos (asincrónico).
        /// </summary>
        public async Task<ResultadoWS> MantenerProductoAsync(ProductoReq req, CancellationToken ct = default(CancellationToken))
        {
            if (req == null)
                return new ResultadoWS { Ok = false, Mensaje = "Solicitud nula." };

            // "AGREGAR" | "MODIFICAR" | "BORRAR"
            string op = req.TipoTransaccion.ToString();
            string precio = req.Precio.ToString(CultureInfo.InvariantCulture);

            // Con tu contrato (MessageContract con WrapperName="MantenerProductoRequest")
            // el cuerpo correcto es el wrapper directo "MantenerProductoRequest".
            string body =
"    <ns:MantenerProductoRequest>\n" +
"      <ns:tipoTransaccion>" + Esc(op) + "</ns:tipoTransaccion>\n" +
"      <ns:numeroProducto>" + Esc(req.NumeroProducto) + "</ns:numeroProducto>\n" +
"      <ns:nombreProducto>" + Esc(req.NombreProducto) + "</ns:nombreProducto>\n" +
"      <ns:precio>" + precio + "</ns:precio>\n" +
"    </ns:MantenerProductoRequest>";

            try
            {
                var xml = await SendSoapAsync(ACTION_MANTENER, body, NS, ct).ConfigureAwait(false);
                return ParseResultado(xml);
            }
            catch (TaskCanceledException)
            {
                return new ResultadoWS { Ok = false, Mensaje = "Tiempo de espera agotado al llamar al servicio." };
            }
            catch (Exception ex)
            {
                return new ResultadoWS { Ok = false, Mensaje = "Error llamando al servicio: " + ex.Message };
            }
        }

        /// <summary>
        /// Versión sincrónica (por si la necesitas).
        /// </summary>
        public ResultadoWS MantenerProducto(ProductoReq req)
        {
            return MantenerProductoAsync(req).GetAwaiter().GetResult();
        }

        // =================== Helpers ===================

        private static ResultadoWS ParseResultado(string xml)
        {
            try
            {
                var doc = XDocument.Parse(xml);

                // ¿Vino un SOAP Fault?
                var fault = doc.Descendants().FirstOrDefault(e => e.Name.LocalName == "Fault");
                if (fault != null)
                {
                    var faultString =
                        (fault.Descendants().FirstOrDefault(e => e.Name.LocalName == "faultstring") ??
                         fault.Descendants().FirstOrDefault(e => e.Name.LocalName == "Text"))?.Value
                        ?? "Error SOAP no especificado.";
                    return new ResultadoWS { Ok = false, Mensaje = faultString };
                }

                // Respuesta normal: busca <resultado> y <mensaje> sin depender del prefijo
                var nodoResultado = doc.Descendants().FirstOrDefault(e => e.Name.LocalName == "resultado");
                var nodoMensaje = doc.Descendants().FirstOrDefault(e => e.Name.LocalName == "mensaje");

                if (nodoResultado == null && nodoMensaje == null)
                    return new ResultadoWS { Ok = false, Mensaje = "No se encontraron nodos 'resultado'/'mensaje' en la respuesta." };

                bool ok = string.Equals(nodoResultado != null ? nodoResultado.Value : null, "true", StringComparison.OrdinalIgnoreCase);
                string msg = nodoMensaje != null ? nodoMensaje.Value : "Sin mensaje";

                return new ResultadoWS { Ok = ok, Mensaje = msg };
            }
            catch (Exception ex)
            {
                return new ResultadoWS { Ok = false, Mensaje = "Error parseando respuesta SOAP: " + ex.Message };
            }
        }

        private static string Esc(string s)
        {
            return System.Security.SecurityElement.Escape(s ?? string.Empty);
        }
    }
}
