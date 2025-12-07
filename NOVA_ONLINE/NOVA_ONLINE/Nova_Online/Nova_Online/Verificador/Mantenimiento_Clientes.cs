using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using System.Net.Sockets;

namespace Nova_Online
{
    public partial class Mantenimiento_Clientes : Form
    {
        public Mantenimiento_Clientes()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }

        private void label10_Click(object sender, EventArgs e)
        {
        }

        private void label5_Click(object sender, EventArgs e)
        {
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Principal principal = new Principal();
            this.Dispose();
            principal.Show();
        }

        // CORRECCIÓN 1: Se añade 'async' al método para permitir 'await'
        private async void button1_Click(object sender, EventArgs e)
        {
            XElement clienteXML = null;
            string xmlString = "";

            // CORRECCIÓN 2: Se define host y port dentro del método (o como constantes de clase)
            string host = "127.0.0.1";
            int port = 5003; 

            // Deshabilita el botón mientras se procesa para evitar doble clic y congelamiento
            button1.Enabled = false;

            try
            {
                // 1. Creación y Serialización del XML
                clienteXML = new XElement("Cliente",
                    new XElement("Identificacion", txtIdentificacion.Text.Trim()),
                    new XElement("Pais", txtPais.Text.Trim()),
                    new XElement("Nombre", txtNombre.Text.Trim()),
                    new XElement("PrimerApellido", txtPriApellido.Text.Trim()),
                    new XElement("SegundoApellido", txtSegApellido.Text.Trim()),
                    new XElement("Correo", txtCorreo.Text.Trim()),
                    new XElement("Telefono", txtTelefono.Text.Trim()),
                    new XElement("Direccion", txtDireccion.Text.Trim()),
                    new XElement("Accion", txtTipo.Text.Trim())
                );
                xmlString = clienteXML.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al construir XML: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                button1.Enabled = true;
                return;
            }

            // Opcional: Mostrar XML solo para depuración
            // MessageBox.Show("Enviando XML:\r\n" + xmlString, "Información", MessageBoxButtons.OK, MessageBoxIcon.Information); 

            try
            {
                using (TcpClient client = new TcpClient())
                {
                    // Conexión Asíncrona (usa 'await')
                    await client.ConnectAsync(host, port);

                    using (NetworkStream stream = client.GetStream())
                    {
                        // 2.1. ENVÍO DE DATOS ASÍNCRONO
                        byte[] dataToSend = Encoding.UTF8.GetBytes(xmlString);
                        await stream.WriteAsync(dataToSend, 0, dataToSend.Length);

                        // 2.2. RECEPCIÓN DE RESPUESTA ASÍNCRONA
                        byte[] buffer = new byte[4096];
                        int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);

                        if (bytesRead > 0)
                        {
                            string respuesta = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                            MessageBox.Show("Respuesta del servidor:\r\n" + respuesta, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            // Servidor cerró el socket sin enviar respuesta
                            MessageBox.Show("El servidor cerró la conexión sin enviar una respuesta.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
            catch (SocketException sex)
            {
                // Error de red (servidor inactivo)
                MessageBox.Show($"ERROR de Socket (Código: {sex.SocketErrorCode}): Asegúrate que el servidor Python esté ejecutándose y el puerto {port} sea correcto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("ERROR inesperado al comunicarse: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                button1.Enabled = true; // Vuelve a habilitar el botón
            }
        } // fin boton enviar

        private void Mantenimiento_Clientes_Load(object sender, EventArgs e)
        {

        }
    } //fin public class
} // fin namespace