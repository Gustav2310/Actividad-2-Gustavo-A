using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Actividad_2
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Acceso login = new Acceso();
            if (login.ShowDialog() == DialogResult.OK)
            {
                Application.Run(new Menu());
            }
        }
    }
}