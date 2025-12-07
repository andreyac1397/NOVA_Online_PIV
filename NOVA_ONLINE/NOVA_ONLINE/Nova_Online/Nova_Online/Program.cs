using System;
using System.Windows.Forms;
using Nova_Online.Usuarios;

namespace Nova_Online
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            using (var f = new FrmLogin())
            {
                if (f.ShowDialog() != DialogResult.OK) return;
            }

            Application.Run(new Principal()); // <-- tu formulario principal
        }
    }
}
