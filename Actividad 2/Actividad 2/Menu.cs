using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Actividad_2
{
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
        }

        private void Menu_Load(object sender, EventArgs e)
        {

        }

        private void menúToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Saludo ventana = new Saludo();
            ventana.ShowDialog();
        }

        private void salirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void datosPersonalesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            InformacionPersonal ventana = new InformacionPersonal();
            ventana.ShowDialog();
        }

        private void operacionesBásicasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OperacionesBasicas ventana = new OperacionesBasicas();
            ventana.ShowDialog();
        }
    }
}
