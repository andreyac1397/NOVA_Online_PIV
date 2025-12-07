using System;
using System.Windows.Forms;
using Nova_Online.Usuarios;
using Nova_Online.Almacen;
using Nova_Online.Modelos;   // <-- para SessionUsuario

namespace Nova_Online
{
    public partial class Principal : Form
    {
        public Principal()
        {
            InitializeComponent();
            this.Load += Principal_Load;   // <-- engancha el Load aquí
        }

        private void Principal_Load(object sender, EventArgs e)
        {
            AplicarPermisosPorTipo(Nova_Online.Modelos.SessionUsuario.Tipo);
        }

        private void AplicarPermisosPorTipo(int tipo)
        {
            // Deshabilitar todo primero
            salidaDeProductosToolStripMenuItem.Enabled = false;
            mantemientoProveedoresToolStripMenuItem.Enabled = false;
            mantenimientoDeProductosToolStripMenuItem.Enabled = false;
            mantenimientoDeClientesToolStripMenuItem.Enabled = false;
            comprasToolStripMenuItem.Enabled = false;

            mantenimientoUsuariosToolStripMenuItem.Enabled = false;
           

            if (tipo == 1) // Empleado: a,b,c,d,h,i
            {
                salidaDeProductosToolStripMenuItem.Enabled = true;
                mantemientoProveedoresToolStripMenuItem.Enabled = true;
                mantenimientoDeProductosToolStripMenuItem.Enabled = true;
                mantenimientoDeClientesToolStripMenuItem.Enabled = true;
                mantenimientoUsuariosToolStripMenuItem.Enabled = true;
                
            }
            else if (tipo == 2) // Cliente: e
            {
                comprasToolStripMenuItem.Enabled = true;
            }
        }




        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void mantemientoProveedoresToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Mantenimiento_Proveedores mantenimiento_Proveedores = new Mantenimiento_Proveedores(this);
            this.Hide();
            mantenimiento_Proveedores.Show();

        }

        private void mantenimientoDeProductosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Entrada_Productos entrada_Productos = new Entrada_Productos(this);
            this.Hide();
            entrada_Productos.Show();


        }

        private void comprasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Nova_Online.Almacen.Compras compras = new Nova_Online.Almacen.Compras(this);
            this.Hide();
            compras.Show();


        }

        private void mantenimientoDeClientesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Mantenimiento_Clientes mantenimiento_Clientes = new Mantenimiento_Clientes();
            mantenimiento_Clientes.Show();
            this.Hide();

        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void salidaDeProductosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Salida_Producto salida_Producto = new Salida_Producto();

            salida_Producto.Show();

            this.Hide();
        }

        private void registroDeBitácorasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Registro_Bitacoracs registro_Bitacoracs = new Registro_Bitacoracs();
            registro_Bitacoracs.Show();
            this.Hide();
        }

        private void mantenimientoUsuariosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmUsuariosEdicion())
            {
                frm.StartPosition = FormStartPosition.CenterParent;
                frm.ShowDialog(this);   // <- modal; al cerrar, regresas al menú
            }
        }
    }
}