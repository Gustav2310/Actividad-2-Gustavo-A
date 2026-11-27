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
    public partial class Acceso : Form
    {
        public Acceso()
        {
            InitializeComponent();
            btnIngresar.Click += btnIngresar_Click;
            btnSalirAcceso.Click += btnSalirAcceso_Click;
            this.AcceptButton = btnIngresar; // Enter = Ingresar
        }

        // Métodos vacíos que el diseñador pudo haber conectado
        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void Acceso_Load(object sender, EventArgs e) { }
        private void txtPassword_TextChanged(object sender, EventArgs e) { }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            if (txtPassword.Text == "1234")
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Contraseña incorrecta", "Acceso denegado");
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private void btnSalirAcceso_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}