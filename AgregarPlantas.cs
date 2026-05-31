using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Numerics;
using System.Text;
using System.Windows.Forms;

namespace AutoGarden
{
    public partial class AgregarPlantas : Form
    {
        GestionPlanta planta = new GestionPlanta();

        public AgregarPlantas()
        {
            InitializeComponent();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
        
           

                FrmClasificacionPlanta frm = new FrmClasificacionPlanta();
                frm.Show();

           

        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (lstPlantas.SelectedIndex == -1)
                {
                    MessageBox.Show(
                        "Seleccione una planta para eliminar.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    return;
                }

                planta.EliminarPlanta(lstPlantas);

                MessageBox.Show(
                    "Planta eliminada correctamente.",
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

        private void btnAbrirClasificacion_Click(object sender, EventArgs e)
        {
            try
            {
                // Validar campos vacíos
                if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                    string.IsNullOrWhiteSpace(txtTipo.Text) ||
                    string.IsNullOrWhiteSpace(txtTemperatura.Text) ||
                    string.IsNullOrWhiteSpace(txtHumedad.Text) ||
                    string.IsNullOrWhiteSpace(txtPh.Text))
                {
                    MessageBox.Show(
                        "Por favor complete todos los campos.",
                        "Campos Vacíos",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                // Validar que sean números
                if (!double.TryParse(txtTemperatura.Text, out _) ||
                    !double.TryParse(txtHumedad.Text, out _) ||
                    !double.TryParse(txtPh.Text, out _))
                {
                    MessageBox.Show(
                        "Temperatura, Humedad y pH deben ser valores numéricos.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    return;
                }

                // Agregar planta
                planta.AgregarPlanta(
                    txtNombre,
                    txtTipo,
                    txtTemperatura,
                    txtHumedad,
                    txtPh,
                    lstPlantas);

                MessageBox.Show(
                    "Planta agregada correctamente.",
                    "Éxito",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // Limpiar campos
                txtNombre.Clear();
                txtTipo.Clear();
                txtTemperatura.Clear();
                txtHumedad.Clear();
                txtPh.Clear();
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

        private void AgregarPlantas_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (lstPlantas.Items.Count == 0)
                {
                    MessageBox.Show(
                        "No hay plantas registradas.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                GenerarDoc gd = new GenerarDoc();

                foreach (var item in lstPlantas.Items)
                {
                    gd.plantas.Add(item.ToString());
                }

                gd.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ocurrió un error al generar el documento: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
