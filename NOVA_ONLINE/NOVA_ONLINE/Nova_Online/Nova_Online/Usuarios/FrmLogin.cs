using System;
using System.Windows.Forms;
using Nova_Online.Autenticacion;      // IAuthClient
using Nova_Online.Modelos;            // LoginDto, SessionUsuario
using Nova_Online.ClientesWS;         // AutenticacionClient

namespace Nova_Online.Usuarios
{
    public partial class FrmLogin : Form
    {
        private readonly IAuthClient _auth;

        public FrmLogin()
        {
            InitializeComponent();

            // Usa SIEMPRE el WS real
            _auth = new AutenticacionClient(); // (opcional) puedes pasar endpointOverride

            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            this.AcceptButton = btnEntrar; // Enter
            this.CancelButton = btnSalir;  // Esc

            if (txtContraseña != null)
                txtContraseña.UseSystemPasswordChar = true;

            if (comboBox1 != null)
            {
                comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
                if (comboBox1.Items.Count == 0)
                {
                    comboBox1.Items.Add("1 - Empleado");
                    comboBox1.Items.Add("2 - Cliente");
                }
                comboBox1.SelectedIndex = 0;
            }

            chkMostrar.CheckedChanged += chkMostrar_CheckedChanged;
            btnEntrar.Click += btnEntrar_Click;
            btnSalir.Click += btnSalir_Click;
            lnkRegistro.LinkClicked += lnkRegistro_LinkClicked;
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {
            txtUsuario?.Focus();
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            // Validaciones básicas de UX
            if (string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                MessageBox.Show("Ingrese el usuario.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtUsuario.Focus();
                return;
            }
            if (string.IsNullOrEmpty(txtContraseña.Text))
            {
                MessageBox.Show("Ingrese la contraseña.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtContraseña.Focus();
                return;
            }

            btnEntrar.Enabled = false;

            var req = new LoginDto.LoginRequest
            {
                Usuario = txtUsuario.Text.Trim(),
                Contrasena = txtContraseña.Text,
                Tipo = (comboBox1.SelectedIndex == 0) ? 1 : 2
            };

            try
            {
                var resp = _auth.Login(req);

                if (!resp.Resultado)
                {
                    MessageBox.Show(resp.Mensaje, "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    btnEntrar.Enabled = true;
                    return;
                }

                // sesión mínima
                SessionUsuario.Id = resp.Id;
                SessionUsuario.Tipo = req.Tipo;

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error de conexión con el servicio de autenticación.\n\n" + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnEntrar.Enabled = true;
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void chkMostrar_CheckedChanged(object sender, EventArgs e)
        {
            if (txtContraseña != null)
                txtContraseña.UseSystemPasswordChar = !chkMostrar.Checked;
        }

        private void lnkRegistro_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (var frm = new FrmRegistro_Usuario())
                frm.ShowDialog(this);
        }

        // Handlers vacíos generados por el diseñador (puedes dejarlos o quitarlos)
        private void label1_Click(object sender, EventArgs e) { }
        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e) { }
        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void label2_Click_1(object sender, EventArgs e) { }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e) { }
        private void txtUsuario_TextChanged(object sender, EventArgs e) { }
        private void txtContraseña_TextChanged(object sender, EventArgs e) { }
        private void flowLayoutPanel1_Paint_1(object sender, PaintEventArgs e) { }
    }
}
