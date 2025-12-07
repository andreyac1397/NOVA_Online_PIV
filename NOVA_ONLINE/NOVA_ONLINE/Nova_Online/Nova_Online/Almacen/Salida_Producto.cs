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
using System.Text.Json;
using System.Net.NetworkInformation;
using System.Net.Sockets;


namespace Nova_Online.Almacen
{
    public partial class Salida_Producto : Form
    {
        public Salida_Producto()
        {
            InitializeComponent();
            SetupDataGridView();
        }

        private void SetupDataGridView()
        { 
            
            dgvProductosSalida.Columns.Clear();
            dgvProductosSalida.AutoGenerateColumns=false;

            dgvProductosSalida.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colCodigoProducto",
                HeaderText = "Cód. Producto",
                ReadOnly = true
            });

            // 2. Cantidad (columna clave)
            dgvProductosSalida.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colCantidad",
                HeaderText = "Cantidad",
                ReadOnly = true
            });

            // 3. Nombre (Para el usuario)
            dgvProductosSalida.Columns.Add(new DataGridViewTextBoxColumn()
            {
                Name = "colNombreProducto",
                HeaderText = "Nombre",
                ReadOnly = true
            });





        }// fin del data columnas

        private async void button1_Click(object sender, EventArgs e)
        {
            //boton de salida 
            const string HOST = "127.0.0.1";
            const int PORT = 5005;
            string numFactura = txtNFactura.Text.Trim();
            string fechaVenta = txtFecha.Text.Trim();

            if (string.IsNullOrWhiteSpace(numFactura) || string.IsNullOrWhiteSpace(fechaVenta) || dgvProductosSalida.Rows.Count == 0)
            {
                MessageBox.Show("Faltan datos de factura, fecha o productos.", "Error de Datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            btnRealizarSalida.Enabled = false;

            try
            {
                // --- 2. CREACIÓN DEL XML DE LA SALIDA ---
                XElement productosContainer = new XElement("Productos");

                foreach (DataGridViewRow row in dgvProductosSalida.Rows)
                {
                    if (row.IsNewRow) continue;

                    string codigo = row.Cells["colCodigoProducto"].Value.ToString().Trim();
                    string cantidad = row.Cells["colCantidad"].Value.ToString().Trim();

                    // Agregamos el producto al XML. Python se encarga de rellenar a longitud fija.
                    productosContainer.Add(new XElement("Producto",
                        new XElement("CodigoProducto", codigo),
                        new XElement("Cantidad", cantidad)
                    ));
                }

                XElement salidaXML = new XElement("Salida",
                    new XElement("NumFactura", numFactura),
                    new XElement("FechaVenta", fechaVenta),
                    productosContainer
                );

                string xmlString = salidaXML.ToString(SaveOptions.DisableFormatting);

                // --- 3. COMUNICACIÓN SOCKET ASÍNCRONA ---
                using (TcpClient client = new TcpClient())
                {
                    await client.ConnectAsync(HOST, PORT);

                    using (NetworkStream stream = client.GetStream())
                    {
                        byte[] dataToSend = Encoding.UTF8.GetBytes(xmlString);
                        await stream.WriteAsync(dataToSend, 0, dataToSend.Length);

                        // RECEPCIÓN DE RESPUESTA (JSON de Verificador 2)
                        byte[] buffer = new byte[4096];
                        int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);

                        if (bytesRead > 0)
                        {
                            string respuestaJson = Encoding.UTF8.GetString(buffer, 0, bytesRead).Trim();

                            // 4. Mostrar el estado y limpiar si es EXITOSO
                            MessageBox.Show(respuestaJson);

                            // Opcional: Deserializar el JSON para una validación más limpia
                            using (JsonDocument doc = JsonDocument.Parse(respuestaJson))
                            {
                                if (doc.RootElement.GetProperty("status").GetString() == "6")
                                {
                                    LimpiarFormulario(); // Limpiar solo si es exitoso
                                }
                            }
                        }
                    }
                }
            }
            catch (SocketException sex)
            {
                MessageBox.Show($"ERROR de Conexión: Verificador 2 debe estar corriendo en {PORT}.", "Error de Conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("ERROR: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnRealizarSalida.Enabled = true;
            }
        }


        private void LimpiarFormulario()
        {
            txtNFactura.Clear();
            txtFecha.Clear();
            dgvProductosSalida.Rows.Clear();
            if (txtAccion != null) txtAccion.Clear();

      
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // boton de añadir producto

            if (string.IsNullOrEmpty(txtCodigoProducto.Text) || string.IsNullOrWhiteSpace(txtCantidad.Text))
            {

                MessageBox.Show("Debe ingresar el código y la cantidad.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;

            }// fin del if 
            if (!int.TryParse(txtCantidad.Text, out int cantidad) || cantidad <= 0)
            {
                MessageBox.Show("La cantidad debe ser un número positivo.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Añadir la fila al DataGridView
            dgvProductosSalida.Rows.Add(
                txtCodigoProducto.Text.Trim(), // CodigoProducto
                cantidad,                      // Cantidad
                "Producto X"                   // Nombre (Asumimos que no lo validamos aquí)
            );

            // Limpiar campos de entrada
            txtCodigoProducto.Clear();
            txtCantidad.Clear();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Principal principal = new Principal();
            this.Dispose();
            principal.Show();
        }
    }// fin del boton de añadir producto
}
