using System;
using System.Windows.Forms;
using Nova_Online.RefAlmacen2;
using Nova_Online.Validaciones;
using Nova_Online.RefAlmacen2;  // <- la Service Reference del WS Proveedores


namespace Nova_Online
{
    public partial class Mantenimiento_Proveedores : Form
    {
        private Form Principal;

        public Mantenimiento_Proveedores(Form principal)
        {
            InitializeComponent();
            Principal = principal;
            this.FormClosed += Mantenimiento_Proveedores_FormClosed;
        }

        private void Mantenimiento_Proveedores_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (Principal != null)
            {
                Principal.Show(); // Mostrar Principal al cerrar esta ventana
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Principal principal = new Principal();
            principal.Show();
            this.Dispose();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Instancia de la clase de validaciones
            Validacion_Proveedorescs validacion = new Validacion_Proveedorescs();

            string cedulaJuridica = txtCedula.Text.Trim();
            string nombre = txtNProveedor.Text.Trim();
            string contacto = txtContacto.Text.Trim();
            string telefono = txtTelefono.Text.Trim();
            string correo = txtCorreo.Text.Trim();
            string estadoTxt = txtEstado.Text.Trim();           // UI: "1"/"2" o "ACTIVO/INACTIVO"
            string transaccionTxt = txtTipoTransaccion.Text.Trim();  // UI: "1"/"2" (si luego usas "3" será BORRAR)

            // === Validaciones (tal y como las tienes) ===
            if (!Validacion_Proveedorescs.ValidaCedula(cedulaJuridica))
            {
                MessageBox.Show("<<< Datos incorrectos (se necesitan 10 dígitos) >>>", "Error de validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!Validacion_Proveedorescs.ValidaNombre(nombre))
            {
                MessageBox.Show("<<< Nombre del proveedor incorrecto >>>", "Error de validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!Validacion_Proveedorescs.ValiddaContado(contacto))
            {
                MessageBox.Show("<<< Contacto inválido, solo texto >>>", "Error de validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!Validacion_Proveedorescs.ValidadTelefono(telefono) || telefono.Length != 8)
            {
                MessageBox.Show("<<< Teléfono inválido, solo números >>>", "Error de validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!Validacion_Proveedorescs.ValidaCorreo(correo))
            {
                MessageBox.Show("<<< Correo inválido >>>", "Error de validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!Validacion_Proveedorescs.ValidaEstado(estadoTxt))
            {
                MessageBox.Show("<<< Estado inválido, solo '1' o '2' >>>", "Error de validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!Validacion_Proveedorescs.ValidaTranssacion(transaccionTxt))
            {
                MessageBox.Show("<<< Transacción inválida, solo '1' o '2' >>>", "Error de validación",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // === Mapear valores de UI -> contrato del WS ===
            string estadoWs = MapEstadoUI(estadoTxt);           // "1"/"2"/"ACTIVO/INACTIVO" -> "A"/"I"
            string tipoWs = MapTipoUI(transaccionTxt);        // "1"->"AGREGAR", "2"->"MODIFICAR" (y "3"->"BORRAR" si luego lo habilitas)
            string cj10 = SoloNumeros(cedulaJuridica);      // 10 dígitos
            string telOnly = SoloNumeros(telefono);

            // === Llamada al WS (RefAlmacen2) ===
            Cursor = Cursors.WaitCursor;
            try
            {
                using (var client = new Almacen2ServiceClient())
                {
                    var req = new MantenerProveedorRequest
                    {
                        TipoTransaccion = tipoWs,
                        CedulaJuridica = cj10,
                        NombreEmpresa = nombre,
                        NombreContacto = contacto,
                        Telefono = telOnly,
                        Correo = correo,
                        Estado = estadoWs
                    };

                    var resp = client.MantenerProveedor(req);

                    MessageBox.Show(
                        resp.Mensaje ?? (resp.Resultado ? "Exitoso" : "Error"),
                        resp.Resultado ? "OK" : "Atención",
                        MessageBoxButtons.OK,
                        resp.Resultado ? MessageBoxIcon.Information : MessageBoxIcon.Error
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error llamando al servicio: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }

        }

        private static string SoloNumeros(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            var sb = new System.Text.StringBuilder(s.Length);
            foreach (var ch in s) if (char.IsDigit(ch)) sb.Append(ch);
            return sb.ToString();
        }

        private static string MapEstadoUI(string e)
        {
            if (string.IsNullOrWhiteSpace(e)) return "A";
            e = e.Trim().ToUpperInvariant();
            if (e == "1" || e == "ACTIVO" || e == "A") return "A";
            if (e == "2" || e == "INACTIVO" || e == "I") return "I";
            return "A";
        }

        private static string MapTipoUI(string t)
        {
            if (string.IsNullOrWhiteSpace(t)) return "AGREGAR";
            t = t.Trim().ToUpperInvariant();
            if (t == "1" || t.StartsWith("AGR")) return "AGREGAR";
            if (t == "2" || t.StartsWith("MOD")) return "MODIFICAR";
            if (t == "3" || t.StartsWith("BOR")) return "BORRAR"; // por si luego habilitas 3 en tu validación
            return "AGREGAR";
        }


        private void Mantenimiento_Proveedores_Load(object sender, EventArgs e)
        {

        }
    }
}

