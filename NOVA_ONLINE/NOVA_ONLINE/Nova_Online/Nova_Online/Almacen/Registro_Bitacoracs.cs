using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.IO;



namespace Nova_Online.Almacen
{
    public partial class Registro_Bitacoracs : Form
    {
        public Registro_Bitacoracs()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFile = new OpenFileDialog();
            openFile.Filter = "Archivos JSON (*.json)|*.json";
            openFile.Title = "Seleccionar archivo de bitácora";

            if (openFile.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // Leer el contenido del archivo JSON
                    string contenido = File.ReadAllText(openFile.FileName);

                    // Intentar formatearlo bonito
                    var jsonObject = JToken.Parse(contenido);
                    string jsonFormateado = jsonObject.ToString(Formatting.Indented);

                    // Mostrar el contenido en el TextBox
                    textBox1.Text = jsonFormateado;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al leer el archivo: " + ex.Message);
                }

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Principal principal = new Principal();
            principal.Show();
            this.Dispose();
        }
    }
}
