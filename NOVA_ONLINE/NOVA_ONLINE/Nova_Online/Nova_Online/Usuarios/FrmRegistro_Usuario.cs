using System;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Nova_Online.Usuarios
{
    public class FrmRegistro_Usuario : Form
    {
        private TextBox txtIdentificacion, txtNombre, txtPrimerApellido, txtSegundoApellido,
                        txtCorreo, txtUsuario, txtContrasena, txtConfirmar;
        private ComboBox cboTipo, cboEstado;   // <-- Estado ahora es ComboBox
        private Label lblMensaje;
        private Button btnGuardar, btnCancelar, btnVerPass;
        private ErrorProvider ep;

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // FrmRegistro_Usuario_SOLO
            // 
            this.ClientSize = new System.Drawing.Size(282, 253);
            this.Name = "FrmRegistro_Usuario_SOLO";
            this.Load += new System.EventHandler(this.FrmRegistro_Usuario_Load);
            this.ResumeLayout(false);

        }

        private void FrmRegistro_Usuario_Load(object sender, EventArgs e)
        {

        }

        public FrmRegistro_Usuario()
        {
            Text = "Registro de Usuario - Nova Online";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false;

            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(600, 720);
            MinimumSize = new Size(560, 640);
            BackColor = Color.White;
            Font = new Font("Segoe UI", 10);

            ep = new ErrorProvider { BlinkStyle = ErrorBlinkStyle.NeverBlink };

            BuildUI();
            WireEvents();
        }

        private void BuildUI()
        {
            var layoutMain = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(16), ColumnCount = 1, RowCount = 3 };
            layoutMain.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layoutMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layoutMain.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            Controls.Add(layoutMain);

            var lblTitulo = new Label { Text = "Registrar nuevo usuario", Font = new Font("Segoe UI Semibold", 18, FontStyle.Bold), Dock = DockStyle.Top, AutoSize = true };
            var lblSub = new Label { Text = "Completa los datos y presiona Guardar.", ForeColor = Color.DimGray, Dock = DockStyle.Top, Padding = new Padding(0, 6, 0, 12), AutoSize = true };
            var header = new Panel { Dock = DockStyle.Top };
            header.Controls.Add(lblSub); header.Controls.Add(lblTitulo);
            layoutMain.Controls.Add(header, 0, 0);

            var card = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16), BorderStyle = BorderStyle.FixedSingle, AutoScroll = true, BackColor = Color.White };
            layoutMain.Controls.Add(card, 0, 1);

            var grid = new TableLayoutPanel { Dock = DockStyle.Top, ColumnCount = 2, AutoSize = true, Padding = new Padding(4) };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            card.Controls.Add(grid);

            Label L(string t) => new Label { Text = t, AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 8, 0, 8) };
            TextBox T()
            {
                // single-line, altura compacta
                var tb = new TextBox { Anchor = AnchorStyles.Left | AnchorStyles.Right, BorderStyle = BorderStyle.FixedSingle };
                tb.AutoSize = false; tb.Multiline = false; tb.Height = 28; tb.WordWrap = false;
                return tb;
            }

            int r = 0;
            grid.Controls.Add(L("Identificación"), 0, r); txtIdentificacion = T(); grid.Controls.Add(txtIdentificacion, 1, r++);
            grid.Controls.Add(L("Nombre"), 0, r); txtNombre = T(); grid.Controls.Add(txtNombre, 1, r++);
            grid.Controls.Add(L("Primer apellido"), 0, r); txtPrimerApellido = T(); grid.Controls.Add(txtPrimerApellido, 1, r++);
            grid.Controls.Add(L("Segundo apellido"), 0, r); txtSegundoApellido = T(); grid.Controls.Add(txtSegundoApellido, 1, r++);
            grid.Controls.Add(L("Correo electrónico"), 0, r); txtCorreo = T(); grid.Controls.Add(txtCorreo, 1, r++);
            grid.Controls.Add(L("Usuario (username)"), 0, r); txtUsuario = T(); grid.Controls.Add(txtUsuario, 1, r++);

            // ---- Contraseña (compacta) con botón Ver ----
            grid.Controls.Add(L("Contraseña (14+ y compleja)"), 0, r);
            var passRow = new TableLayoutPanel { ColumnCount = 2, Dock = DockStyle.Fill, AutoSize = true };
            passRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            passRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 80F));
            txtContrasena = T(); txtContrasena.UseSystemPasswordChar = true;
            btnVerPass = new Button { Text = "Ver", Height = 32, Dock = DockStyle.None, Margin = new Padding(6, 6, 0, 0) };
            passRow.Controls.Add(txtContrasena, 0, 0);
            passRow.Controls.Add(btnVerPass, 1, 0);
            grid.Controls.Add(passRow, 1, r++);

            grid.Controls.Add(L("Confirmar contraseña"), 0, r); txtConfirmar = T(); txtConfirmar.UseSystemPasswordChar = true; grid.Controls.Add(txtConfirmar, 1, r++);

            grid.Controls.Add(L("Tipo (1=Empleado, 2=Cliente)"), 0, r);
            cboTipo = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Anchor = AnchorStyles.Left | AnchorStyles.Right, Height = 28 };
            cboTipo.Items.AddRange(new object[] { "1 - Empleado", "2 - Cliente" }); cboTipo.SelectedIndex = 0;
            grid.Controls.Add(cboTipo, 1, r++);

            // ---- Estado como ComboBox (por pedido) ----
            grid.Controls.Add(L("Estado"), 0, r);
            cboEstado = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Anchor = AnchorStyles.Left | AnchorStyles.Right, Height = 28 };
            cboEstado.Items.AddRange(new object[] { "Activo", "Inactivo" });
            cboEstado.SelectedIndex = 0; // nuevos en Activo
            grid.Controls.Add(cboEstado, 1, r++);

            lblMensaje = new Label { AutoSize = true, ForeColor = Color.Firebrick, Margin = new Padding(0, 12, 0, 0) };
            grid.SetColumnSpan(lblMensaje, 2);
            grid.Controls.Add(lblMensaje, 0, r++);

            var footer = new FlowLayoutPanel { FlowDirection = FlowDirection.RightToLeft, Dock = DockStyle.Fill, WrapContents = false };
            btnGuardar = new Button { Text = "Guardar", Width = 120, Height = 38, Margin = new Padding(8) };
            btnCancelar = new Button { Text = "Cancelar", Width = 120, Height = 38, Margin = new Padding(8), DialogResult = DialogResult.Cancel };
            footer.Controls.Add(btnGuardar); footer.Controls.Add(btnCancelar);
            layoutMain.Controls.Add(footer, 0, 2);

            AcceptButton = btnGuardar; CancelButton = btnCancelar;
        }

        private void WireEvents()
        {
            btnVerPass.Click += (_, __) =>
            {
                bool oculto = txtContrasena.UseSystemPasswordChar;
                txtContrasena.UseSystemPasswordChar = !oculto;
                txtConfirmar.UseSystemPasswordChar = !oculto;
                btnVerPass.Text = oculto ? "Ocultar" : "Ver";
            };

            btnGuardar.Click += async (_, __) =>
            {
                if (!ValidarTodo())
                    return;

                try
                {
                    // Construir solicitud con los valores del formulario
                    var cliente = new Nova_Online.ClientesWS.AutenticacionClient();

                    var resultado = await Task.Run(() =>
                        cliente.RegistrarUsuario(
                            txtIdentificacion.Text.Trim(),
                            txtNombre.Text.Trim(),
                            txtPrimerApellido.Text.Trim(),
                            txtSegundoApellido.Text.Trim(),
                            txtCorreo.Text.Trim(),
                            txtUsuario.Text.Trim(),
                            txtContrasena.Text,
                            cboEstado.SelectedItem?.ToString() ?? "Activo",
                            cboTipo.SelectedIndex == 0 ? 1 : 2
                        )
                    );

                    if (resultado.Resultado)
                    {
                        MessageBox.Show(resultado.Mensaje, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show(resultado.Mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al conectar con el WS de autenticación:\n\n{ex.Message}",
                                    "Error de conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };


            // Validación en vivo
            txtIdentificacion.TextChanged += (_, __) => ValidarIdentificacion();
            txtNombre.TextChanged += (_, __) => ValidarNombre(txtNombre, "Nombre");
            txtPrimerApellido.TextChanged += (_, __) => ValidarNombre(txtPrimerApellido, "Primer apellido");
            txtSegundoApellido.TextChanged += (_, __) => ValidarNombre(txtSegundoApellido, "Segundo apellido");
            txtCorreo.TextChanged += (_, __) => ValidarCorreo();
            txtUsuario.TextChanged += (_, __) => ValidarUsuario();
            txtContrasena.TextChanged += (_, __) => ValidarPassword();
            txtConfirmar.TextChanged += (_, __) => ValidarConfirmar();
        }

        // ---------------- Validaciones compactas ----------------
        private bool ValidarIdentificacion()
        {
            var v = txtIdentificacion.Text.Trim();
            bool ok = Regex.IsMatch(v, @"^\d{10}$");
            ep.SetError(txtIdentificacion, ok ? "" : "10 dígitos.");
            return ok;
        }
        private bool ValidarNombre(TextBox tb, string campo)
        {
            var v = tb.Text.Trim();
            bool ok = v.Length > 0 && Regex.IsMatch(v, @"^[A-Za-zÁÉÍÓÚáéíóúÑñ ]+$");
            ep.SetError(tb, ok ? "" : $"{campo} inválido.");
            return ok;
        }
        private bool ValidarCorreo()
        {
            var v = txtCorreo.Text.Trim();
            bool ok = Regex.IsMatch(v, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
            ep.SetError(txtCorreo, ok ? "" : "Correo inválido."); return ok;
        }
        private bool ValidarUsuario()
        {
            var v = txtUsuario.Text.Trim();
            bool ok = v.Length >= 4; ep.SetError(txtUsuario, ok ? "" : "Mínimo 4."); return ok;
        }
        private bool ValidarPassword()
        {
            var p = txtContrasena.Text;
            bool ok = p.Length >= 14 && Regex.IsMatch(p, @"[A-Z]") && Regex.IsMatch(p, @"[a-z]") &&
                      Regex.IsMatch(p, @"\d") && Regex.IsMatch(p, @"[^\w\s]");
            ep.SetError(txtContrasena, ok ? "" : "14+ con mayús, minús, número y especial.");
            if (txtConfirmar.Text.Length > 0) ValidarConfirmar();
            return ok;
        }
        private bool ValidarConfirmar()
        {
            bool ok = txtContrasena.Text == txtConfirmar.Text && txtConfirmar.Text.Length > 0;
            ep.SetError(txtConfirmar, ok ? "" : "No coincide."); return ok;
        }
        private bool ValidarTodo()
        {
            bool ok =
                ValidarIdentificacion() &
                ValidarNombre(txtNombre, "Nombre") &
                ValidarNombre(txtPrimerApellido, "Primer apellido") &
                ValidarNombre(txtSegundoApellido, "Segundo apellido") &
                ValidarCorreo() &
                ValidarUsuario() &
                ValidarPassword() &
                ValidarConfirmar();

            lblMensaje.ForeColor = ok ? Color.SeaGreen : Color.Firebrick;
            lblMensaje.Text = ok ? "" : "Corrige los campos marcados.";
            return ok;
        }
    }
}
