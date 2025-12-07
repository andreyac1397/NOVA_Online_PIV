using System;
using System.Drawing;
using System.Windows.Forms;
using Nova_Online.ClientesWS;                // AutenticacionClient
using RefAuth = Nova_Online.RefAutenticacion;

namespace Nova_Online.Usuarios
{
    // Form 100% por código, sin Designer
    public class FrmUsuariosEdicion : Form
    {
        // --- Controles ---
        Label lblTitulo, lblBuscar, lblIdent, lblNombre, lblPAp, lblSAp, lblCorreo, lblUser, lblPass, lblEstado, lblTipo;
        TextBox txtBuscar, txtIdent, txtNombre, txtPAp, txtSAp, txtCorreo, txtUser, txtPass;
        ComboBox cboEstado, cboTipo;
        Button btnBuscar, btnModificar, btnLimpiar, btnCerrar;
        GroupBox grp;

        // --- Cliente WS ---
        private readonly AutenticacionClient _auth; // usa el endpoint por defecto del Service Reference

        public FrmUsuariosEdicion()
        {
            _auth = new AutenticacionClient(); // si quieres forzar endpoint: new AutenticacionClient("https://localhost:44323/WebService1.asmx");
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            Text = "Usuarios - Edición";
            StartPosition = FormStartPosition.CenterScreen;
            AutoScaleMode = AutoScaleMode.Font;
            Font = new Font("Segoe UI", 9F);
            ClientSize = new Size(980, 560);
            KeyPreview = true;
            DoubleBuffered = true;

            // ---------- Encabezado / búsqueda ----------
            lblTitulo = new Label
            {
                Text = "Administración de Usuarios · Modificar",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(18, 16)
            };

            lblBuscar = new Label { Text = "Identificación:", AutoSize = true, Location = new Point(20, 60) };
            txtBuscar = new TextBox { Location = new Point(120, 56), Width = 260, TabIndex = 0, MaxLength = 12 };
            btnBuscar = new Button { Text = "Buscar", Location = new Point(390, 54), Width = 100, TabIndex = 1 };
            btnBuscar.Click += btnBuscar_Click;
            AcceptButton = btnBuscar;

            // ---------- Grupo de datos ----------
            grp = new GroupBox
            {
                Text = "Datos del usuario",
                Location = new Point(18, 100),
                Size = new Size(940, 360),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
            };

            int col1X = 20, labelW = 130, w = 260, padCols = 48;
            int col2X = col1X + labelW + w + padCols;
            int y = 30, inc = 44;

            // Columna izquierda
            lblIdent = new Label { Text = "Identificación:", AutoSize = true, Location = new Point(col1X, y) };
            txtIdent = new TextBox { Location = new Point(col1X + labelW, y - 4), Width = w, ReadOnly = true, TabIndex = 2, TabStop = false };

            y += inc;
            lblNombre = new Label { Text = "Nombre:", AutoSize = true, Location = new Point(col1X, y) };
            txtNombre = new TextBox { Location = new Point(col1X + labelW, y - 4), Width = w, TabIndex = 3 };

            y += inc;
            lblPAp = new Label { Text = "Primer Apellido:", AutoSize = true, Location = new Point(col1X, y) };
            txtPAp = new TextBox { Location = new Point(col1X + labelW, y - 4), Width = w, TabIndex = 4 };

            y += inc;
            lblSAp = new Label { Text = "Segundo Apellido:", AutoSize = true, Location = new Point(col1X, y) };
            txtSAp = new TextBox { Location = new Point(col1X + labelW, y - 4), Width = w, TabIndex = 5 };

            // Columna derecha
            y = 30;
            lblCorreo = new Label { Text = "Correo electrónico:", AutoSize = true, Location = new Point(col2X, y) };
            txtCorreo = new TextBox { Location = new Point(col2X + labelW, y - 4), Width = w, TabIndex = 6 };

            y += inc;
            lblUser = new Label { Text = "Usuario:", AutoSize = true, Location = new Point(col2X, y) };
            txtUser = new TextBox { Location = new Point(col2X + labelW, y - 4), Width = w, TabIndex = 7 };

            y += inc;
            lblPass = new Label { Text = "Contraseña:", AutoSize = true, Location = new Point(col2X, y) };
            txtPass = new TextBox { Location = new Point(col2X + labelW, y - 4), Width = w, UseSystemPasswordChar = true, TabIndex = 8 };

            y += inc;
            lblEstado = new Label { Text = "Estado:", AutoSize = true, Location = new Point(col2X, y) };
            cboEstado = new ComboBox
            {
                Location = new Point(col2X + labelW, y - 6),
                Width = w,
                DropDownStyle = ComboBoxStyle.DropDownList,
                TabIndex = 9
            };
            cboEstado.Items.AddRange(new object[] { "Activo", "Inactivo" });

            y += inc;
            lblTipo = new Label { Text = "Tipo:", AutoSize = true, Location = new Point(col2X, y) };
            cboTipo = new ComboBox
            {
                Location = new Point(col2X + labelW, y - 6),
                Width = w,
                DropDownStyle = ComboBoxStyle.DropDownList,
                TabIndex = 10
            };
            cboTipo.Items.AddRange(new object[] { "1 - Empleado", "2 - Cliente" });

            grp.Controls.AddRange(new Control[] {
                lblIdent, txtIdent, lblNombre, txtNombre, lblPAp, txtPAp, lblSAp, txtSAp,
                lblCorreo, txtCorreo, lblUser, txtUser, lblPass, txtPass, lblEstado, cboEstado, lblTipo, cboTipo
            });

            // Botones
            btnModificar = new Button
            {
                Text = "Modificar",
                Location = new Point(18, 480),
                Size = new Size(110, 32),
                TabIndex = 11,
                Anchor = AnchorStyles.Left | AnchorStyles.Bottom
            };
            btnModificar.Click += btnModificar_Click;

            btnLimpiar = new Button
            {
                Text = "Limpiar",
                Location = new Point(138, 480),
                Size = new Size(110, 32),
                TabIndex = 12,
                Anchor = AnchorStyles.Left | AnchorStyles.Bottom
            };
            btnLimpiar.Click += (s, e) => { LimpiarCampos(); txtBuscar.Clear(); txtBuscar.Focus(); };

            btnCerrar = new Button
            {
                Text = "Cerrar",
                Location = new Point(268, 480),
                Size = new Size(110, 32),
                TabIndex = 13,
                Anchor = AnchorStyles.Left | AnchorStyles.Bottom
            };
            btnCerrar.Click += (s, e) => Close();

            // Agregar al Form
            Controls.Add(lblTitulo);
            Controls.Add(lblBuscar);
            Controls.Add(txtBuscar);
            Controls.Add(btnBuscar);
            Controls.Add(grp);
            Controls.Add(btnModificar);
            Controls.Add(btnLimpiar);
            Controls.Add(btnCerrar);

            CancelButton = btnCerrar;
            KeyDown += (s, e) => { if (e.Control && e.KeyCode == Keys.S) btnModificar.PerformClick(); };
        }

        // ======= Eventos =======
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string id = txtBuscar.Text.Trim();
            if (string.IsNullOrEmpty(id))
            {
                MessageBox.Show("Digite una identificación para buscar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBuscar.Focus();
                return;
            }

            // No hay WS de consulta todavía: pre–cargamos la identificación
            txtIdent.Text = id;
            cboEstado.SelectedIndex = 0; // Activo por defecto
            cboTipo.SelectedIndex = 0;   // 1 - Empleado por defecto
            txtNombre.Focus();
            //si tengo tiempo agregrar esto para que sea mas practico modifcar usuarios
           
        }


        private void btnModificar_Click(object sender, EventArgs e)
        {
            string ident = txtIdent.Text.Trim();
            string nombre = txtNombre.Text.Trim();
            string pAp = txtPAp.Text.Trim();
            string sAp = txtSAp.Text.Trim();
            string correo = txtCorreo.Text.Trim();
            string usuario = txtUser.Text.Trim();
            string pass = txtPass.Text; // puede incluir espacios
            string estado = cboEstado.SelectedItem as string ?? "";
            int tipo = (cboTipo.SelectedIndex == 0) ? 1 : (cboTipo.SelectedIndex == 1 ? 2 : 0);

            // Validación mínima (el WS hace la validación formal)
            if (string.IsNullOrEmpty(ident) || string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(pAp) ||
                string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(pass) || string.IsNullOrEmpty(estado) || tipo == 0)
            {
                MessageBox.Show("Complete los campos obligatorios.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Cursor = Cursors.WaitCursor;

                // 1) Modificar datos generales (usuario/contraseña via cliente se cifran)
                RefAuth.RespuestaGeneral r1 = _auth.ModificarUsuario(
                    identificacion: ident,
                    nombre: nombre,
                    primerApellido: pAp,
                    segundoApellido: sAp,
                    correo: correo,
                    usuarioPlano: usuario,
                    contrasenaPlano: pass
                );

                // 2) Cambiar estado (siempre ejecutamos: si no hay cambios, el WS responderá acorde)
                RefAuth.RespuestaGeneral r2 = _auth.CambiarEstadoUsuario(ident, estado);

                // Mensaje combinado
                string m1 = $"Modificar: {(r1?.Resultado == true ? "OK" : "ERROR")} {(r1?.Mensaje ?? "")}";
                string m2 = $"Estado: {(r2?.Resultado == true ? "OK" : "SIN CAMBIO/ERROR")} {(r2?.Mensaje ?? "")}";
                if ((r1?.Resultado == true) && (r2?.Resultado == true))
                {
                    MessageBox.Show($"Cambios aplicados.\n\n{m1}\n{m2}", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"Revisar respuestas del servicio:\n\n{m1}\n{m2}", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al modificar/cambiar estado:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        // ======= Helpers =======
        public void CargarCampos(string ident, string nombre, string pAp, string sAp,
                                 string correo, string usuario, string estado, int tipo, string pass = "")
        {
            txtIdent.Text = ident ?? "";
            txtNombre.Text = nombre ?? "";
            txtPAp.Text = pAp ?? "";
            txtSAp.Text = sAp ?? "";
            txtCorreo.Text = correo ?? "";
            txtUser.Text = usuario ?? "";
            txtPass.Text = pass ?? "";
            cboEstado.SelectedIndex = string.Equals(estado, "Activo", StringComparison.OrdinalIgnoreCase) ? 0 : 1;
            cboTipo.SelectedIndex = (tipo == 1) ? 0 : 1;
        }

        private void LimpiarCampos()
        {
            txtIdent.Clear(); txtNombre.Clear(); txtPAp.Clear(); txtSAp.Clear();
            txtCorreo.Clear(); txtUser.Clear(); txtPass.Clear();
            cboEstado.SelectedIndex = -1; cboTipo.SelectedIndex = -1;
        }
    }
}
