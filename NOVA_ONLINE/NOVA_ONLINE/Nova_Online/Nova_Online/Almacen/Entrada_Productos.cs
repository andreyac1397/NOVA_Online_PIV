using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using Nova_Online.RefAlmacen;      // <- Service Reference (RefAlmacen)
using Nova_Online.Validaciones;    // <- Tu clase de validación

namespace Nova_Online
{
    public partial class Entrada_Productos : Form
    {
        private readonly Form _principal;
        private readonly AlmacenServiceClient _ws;

        public Entrada_Productos(Form principal)
        {
            InitializeComponent();
            _principal = principal;

            // Si tu endpoint tiene otro nombre en App.config, pásalo aquí:
            // _ws = new AlmacenServiceClient("BasicHttpBinding_IAlmacenService");
            _ws = new AlmacenServiceClient();

            this.Load += Entrada_Productos_Load;
            this.FormClosed += Entrada_Productos_FormClosed;
        }

        private void Entrada_Productos_Load(object sender, EventArgs e)
        {
            if (comboBox1.Items.Count == 0)
            {
                comboBox1.Items.AddRange(new object[] { "1-Agregar", "2-Modificar", "3-Borrar" });
                comboBox1.SelectedIndex = 0;
            }
        }

        private void Entrada_Productos_FormClosed(object sender, FormClosedEventArgs e)
        {
            try
            {
                if (_ws.State == System.ServiceModel.CommunicationState.Faulted) _ws.Abort();
                else _ws.Close();
            }
            catch
            {
                _ws.Abort();
            }

            _principal?.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            _principal?.Show();
            this.Dispose();
        }

        private static string MapearTipoWS(string t)
        {
            switch (t.Trim())
            {
                case "1": return "AGREGAR";
                case "2": return "MODIFICAR";
                case "3": return "BORRAR";
                default: return "AGREGAR";
            }
        }

        // BOTÓN GUARDAR
        private async void button1_Click(object sender, EventArgs e)
        {
            // ===== Validaciones =====
            string numeroProducto = txtCodigo.Text?.Trim();
            string nombre = txtNombre.Text?.Trim();
            string precioTexto = txtPrecio.Text?.Trim();
            string tipoTexto = comboBox1.SelectedItem?.ToString(); // "1-Agregar", etc.

            if (tipoTexto == null)
            {
                MessageBox.Show("Seleccione un tipo de operación.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string tipo = tipoTexto.Split('-')[0]; // "1" | "2" | "3"

            if (!Validacion_Productos.TipoValido(tipo))
            {
                MessageBox.Show("Tipo inválido (1, 2 o 3).", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!Validacion_Productos.NumeroProductoValido(numeroProducto))
            {
                MessageBox.Show("El número de producto debe ser entero positivo (≤ 10 dígitos).", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!Validacion_Productos.NombreValido(nombre))
            {
                MessageBox.Show("El nombre no debe estar vacío y máx. 90 caracteres.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!Validacion_Productos.PrecioValido(precioTexto, out decimal precio))
            {
                MessageBox.Show("El precio debe ser decimal positivo.", "Validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // ===== Llamada al WS =====
            // OJO: Las propiedades van en MantenerProductoRequest (DataContract)
            var inner = new MantenerProductoRequest
            {
                TipoTransaccion = MapearTipoWS(tipo),
                NumeroProducto = numeroProducto,
                NombreProducto = nombre,
                Precio = precio
            };

            // Se envuelve en el MessageContract MantenerProductoRequest1
            var req = new MantenerProductoRequest1 { request = inner };

            try
            {
                button1.Enabled = false;
                UseWaitCursor = true;

                // Si tu referencia generó async:
                MantenerProductoResponse1 respWrapper = await _ws.MantenerProductoAsync(req);
                // Si solo tienes sync, usa:
                // MantenerProductoResponse1 respWrapper = _ws.MantenerProducto(req);

                // La respuesta real viene dentro de MantenerProductoResult
                bool ok = respWrapper.MantenerProductoResult.Resultado;
                string msg = respWrapper.MantenerProductoResult.Mensaje;

                MessageBox.Show($"{(ok ? "✔" : "✖")} {msg}",
                    "WS Almacén",
                    MessageBoxButtons.OK,
                    ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error llamando al WS: " + ex.Message,
                    "WS Almacén", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                UseWaitCursor = false;
                button1.Enabled = true;

                // Dependiendo de tu proxy, puede existir CloseAsync o no.
                
            }
        }
    }
}
