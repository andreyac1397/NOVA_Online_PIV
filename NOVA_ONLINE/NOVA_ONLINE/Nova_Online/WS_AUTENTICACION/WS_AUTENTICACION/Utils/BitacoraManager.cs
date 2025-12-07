using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.IO;
using System.Web.Hosting;
using Newtonsoft.Json;
using WS_AUTENTICACION.Encriptacion;


namespace WS_AUTENTICACION.Utils
{
    public static class BitacoraManager
    {
        private static readonly string RutaBitacoras;

        static BitacoraManager()
        {
            //Inicializar la ruta de bitácoras
            RutaBitacoras = HostingEnvironment.MapPath("~/Bitacoras/");
            if (RutaBitacoras == null)
            {
                //Fallback si no está en contexto web
                RutaBitacoras = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Bitacoras");
            }
        }

        public static void Registrar(string metodo, string usuario, string solicitud, string respuesta)
        {
            try
            {
                //Crear directorio si no existe
                if (!Directory.Exists(RutaBitacoras))
                {
                    Directory.CreateDirectory(RutaBitacoras);
                }

                //Crear objeto de bitácora CON DATOS ENCRIPTADOS
                var registroBitacora = new
                {
                    FechaBitacora = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    Metodo = metodo,
                    Usuario = EncriptacionHelper.Encriptar(usuario ?? "Anónimo"), //Encriptado
                    Solicitud = EncriptacionHelper.Encriptar(solicitud), //Encriptado
                    Respuesta = respuesta
                };

                //Convertir a JSON
                string jsonRegistro = JsonConvert.SerializeObject(registroBitacora, Formatting.Indented);

                //Nombre del archivo por fecha
                string nombreArchivo = $"Bitacora_{DateTime.Now:yyyyMMdd}.txt";
                string rutaCompleta = Path.Combine(RutaBitacoras, nombreArchivo);

                //Escribir en el archivo
                File.AppendAllText(rutaCompleta, jsonRegistro + Environment.NewLine + "---" + Environment.NewLine);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en bitácora: {ex.Message}");
            }
        }
    }
}