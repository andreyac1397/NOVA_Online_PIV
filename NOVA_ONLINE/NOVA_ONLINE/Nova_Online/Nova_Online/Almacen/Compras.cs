using Nova_Online.RefAlmacen3;
using Nova_Online.Validaciones;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Nova_Online.Almacen
{
    public partial class Compras : Form
    {
        private Principal _principal;
        public Compras(Principal principal)
        {
            InitializeComponent();
            _principal = principal;

        }


        private void Compras_Load(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            _principal.Show(); // muestra el principal que estaba abierto
            this.Dispose();
        }

        

        private void button2_Click(object sender, EventArgs e)
            {
            string numeroIngreso = txtNumeroIngreso.Text.Trim();
            string fechaCompra = txtFechaCompra.Text.Trim();
            string cedulaJuridica = txtCedula.Text.Trim();
            string codigoProducto = txtCodigoProducto.Text.Trim();
            string cantidad = txtCantidad.Text.Trim();

            // Validaciones básicas
            if (numeroIngreso.Length != 10 || !long.TryParse(numeroIngreso, out _))
            {
                MessageBox.Show("Número de ingreso inválido (10 dígitos numéricos)", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (fechaCompra.Length != 8 || !DateTime.TryParseExact(fechaCompra, "yyyyMMdd", null,
                System.Globalization.DateTimeStyles.None, out DateTime fecha) || fecha > DateTime.Now)
            {
                MessageBox.Show("Fecha inválida (formato YYYYMMDD y no futura)", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (cedulaJuridica.Length != 10 || !long.TryParse(cedulaJuridica, out _))
            {
                MessageBox.Show("Cédula Jurídica inválida (10 dígitos numéricos)", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(codigoProducto, out int cod) || cod <= 0)
            {
                MessageBox.Show("Código de producto inválido (entero positivo)", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(cantidad, out int cant) || cant <= 0)
            {
                MessageBox.Show("Cantidad inválida (entero positivo)", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                // Crear cliente del WS3
                ComprasClient client = new ComprasClient();

                // Crear la solicitud
                CompraRequest request = new CompraRequest
                {
                    NumeroIngreso = numeroIngreso,
                    FechaCompra = fechaCompra,
                    CedulaJuridica = txtCedula.Text,
                    CodigoProducto = codigoProducto,
                    Cantidad = cant
                };


                // Llamar al WS
                StandardResponse resp = client.RegistrarCompra(request);

                // Mostrar mensaje
                MessageBoxIcon icon = resp.Resultado ? MessageBoxIcon.Information : MessageBoxIcon.Error;
                MessageBox.Show(resp.Mensaje, "Respuesta del WS3", MessageBoxButtons.OK, icon);

                client.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al conectar con el servicio: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


    private void label2_Click(object sender, EventArgs e)
        {

        }

        private void txtTipoTransaccion_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtNumeroIngreso_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtFechaCompra_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtCedula_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtCodigoProducto_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtCantidad_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
