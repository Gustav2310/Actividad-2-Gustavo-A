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
    public partial class InformacionPersonal : Form
    {
        public InformacionPersonal()
        {
            InitializeComponent();
            cboEstadoCivil.Items.AddRange(new string[] { "Soltero", "Casado", "Divorciado", "Viudo" });
            cboEnfermedad.Items.AddRange(new string[] { "Diabetes", "Hipertensión", "Asma", "Otra" });
            cboAlergias.Items.AddRange(new string[] { "Polen", "Medicamentos", "Alimentos", "Polvo", "Otra" });
            cboOperacion.Items.AddRange(new string[] { "Apendicitis", "Amígdalas", "Fractura", "Cesárea", "Otra" });
            cboEjercicio.Items.AddRange(new string[] { "Diario", "3 veces por semana", "Una vez por semana", "Ocasionalmente" });
        }

        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (tabControl1.SelectedIndex == 0)
            {
                string sexo = rbHombre.Checked ? "Hombre" : rbMujer.Checked ? "Mujer" : "No seleccionado";
                MessageBox.Show(
                    "Nombre: " + txtNombre.Text + " " + txtApellido23.Text +
                    "\nDirección: " + txtDireccion23.Text +
                    "\nCiudad: " + txtCiudad23.Text +
                    "\nFecha de nacimiento: " + dtpNacimiento.Value.ToShortDateString() +
                    "\nEstado civil: " + cboEstadoCivil.Text +
                    "\nSexo: " + sexo,
                    "Datos personales");
            }
            else
            {
                MessageBox.Show(
                    "Enfermedad: " + Respuesta(rbEnfermedadSi, rbEnfermedadNo, cboEnfermedad.Text) +
                    "\nAlergias: " + Respuesta(rbAlergiasSi, rbAlergiasNo, cboAlergias.Text) +
                    "\nOperaciones: " + Respuesta(rbOperadoSi, rbOperadoNo, cboOperacion.Text) +
                    "\nEjercicio: " + Respuesta(rbEjercicioSi, rbEjercicioNo, cboEjercicio.Text) +
                    "\nDepresión: " + Respuesta(rbDepresionSi, rbDepresionNo, ""),
                    "Datos clínicos");
            }
        }

        private string Respuesta(RadioButton si, RadioButton no, string detalle)
        {
            if (si.Checked) return string.IsNullOrEmpty(detalle) ? "Sí" : "Sí - " + detalle;
            if (no.Checked) return "No";
            return "Sin responder";
        }
    }
}