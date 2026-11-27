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
    public partial class OperacionesBasicas : Form
    {
        public OperacionesBasicas()
        {
            InitializeComponent();

            // Conexión de los botones desde el código
            btnSuma.Click += btnSuma_Click;
            btnResta.Click += btnResta_Click;
            btnMultiplicacion.Click += btnMultiplicacion_Click;
            btnDivision.Click += btnDivision_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            btnRegresar.Click += btnRegresar_Click;
        }

        // Lee los 6 números; si alguno no es válido, avisa y devuelve false
        private bool LeerNumeros(out double[] n)
        {
            n = new double[6];
            TextBox[] cajas = { txtNum1, txtNum2, txtNum3, txtNum4, txtNum5, txtNum6 };
            for (int i = 0; i < 6; i++)
            {
                if (!double.TryParse(cajas[i].Text, out n[i]))
                {
                    MessageBox.Show("Escribe un número válido en el campo " + (i + 1) + ".", "Dato inválido");
                    cajas[i].Focus();
                    return false;
                }
            }
            return true;
        }

        // Métodos vacíos que el diseñador pudo haber conectado (no borrar)
        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }
        private void label7_Click(object sender, EventArgs e) { }
        private void label8_Click(object sender, EventArgs e) { }
        private void label9_Click(object sender, EventArgs e) { }
        private void OperacionesBasicas_Load(object sender, EventArgs e) { }
        private void btnSuma_Click_1(object sender, EventArgs e) { }
        private void btnResta_Click_1(object sender, EventArgs e) { }
        private void btnMultiplicacion_Click_1(object sender, EventArgs e) { }
        private void btnDivision_Click_1(object sender, EventArgs e) { }
        private void btnLimpiar_Click_1(object sender, EventArgs e) { }
        private void btnRegresar_Click_1(object sender, EventArgs e) { }

        private void btnSuma_Click(object sender, EventArgs e)
        {
            double[] n;
            if (!LeerNumeros(out n)) return;
            double r = 0;
            for (int i = 0; i < 6; i++) r += n[i];
            txtResultado.Text = r.ToString();
        }

        private void btnResta_Click(object sender, EventArgs e)
        {
            double[] n;
            if (!LeerNumeros(out n)) return;
            double r = n[0];
            for (int i = 1; i < 6; i++) r -= n[i];
            txtResultado.Text = r.ToString();
        }

        private void btnMultiplicacion_Click(object sender, EventArgs e)
        {
            double[] n;
            if (!LeerNumeros(out n)) return;
            double r = 1;
            for (int i = 0; i < 6; i++) r *= n[i];
            txtResultado.Text = r.ToString();
        }

        private void btnDivision_Click(object sender, EventArgs e)
        {
            double[] n;
            if (!LeerNumeros(out n)) return;
            double r = n[0];
            for (int i = 1; i < 6; i++)
            {
                if (n[i] == 0)
                {
                    MessageBox.Show("No se puede dividir entre cero.", "Error");
                    return;
                }
                r /= n[i];
            }
            txtResultado.Text = r.ToString();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNum1.Clear();
            txtNum2.Clear();
            txtNum3.Clear();
            txtNum4.Clear();
            txtNum5.Clear();
            txtNum6.Clear();
            txtResultado.Clear();
            txtNum1.Focus();
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}