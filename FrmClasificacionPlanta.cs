using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;


namespace AutoGarden
{
    public partial class FrmClasificacionPlanta : Form
    {
        public FrmClasificacionPlanta()
        {
            InitializeComponent();
        }

        private void FrmClasificacionPlanta_Load(
            object sender,
            EventArgs e)
        {
            cmbTipoPlanta.Items.Clear();

            foreach (GestionPlanta p in GestionPlanta.lstPlantas)
            {
                cmbTipoPlanta.Items.Add(p.Nombre);
            }
        }

        private void cmbTipo_SelectedIndexChanged(object sender, EventArgs e)
        {

            int i = cmbTipoPlanta.SelectedIndex; if (i >= 0) 
            {
                txtNombre.Text = GestionPlanta.lstPlantas[i].Nombre; 
                txtTipo.Text = GestionPlanta.lstPlantas[i].Tipo; 
                txtTemperatura.Text = GestionPlanta.lstPlantas[i].TemperaturaIdeal; 
                txtHumedad.Text = GestionPlanta.lstPlantas[i].HumedadIdeal; 
                txtPh.Text = GestionPlanta.lstPlantas[i].PhIdeal; 
            }

        }

        private void btnFinalizarRegistro_Click(
            object sender,
            EventArgs e)
        {
            //MessageBox.Show(
            // "Clasificación registrada");

            try
            {
                // Verificar si el usuario seleccionó una planta
                if (cmbTipoPlanta.SelectedIndex == -1)
                {
                    MessageBox.Show(
                        "Seleccione una opción en el ComboBox.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                MessageBox.Show(
                    "Clasificación registrada",
                    "Éxito",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ocurrió un error: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }





        }

        private void label1_Click(
            object sender,
            EventArgs e)
        {

        }
    }
}



