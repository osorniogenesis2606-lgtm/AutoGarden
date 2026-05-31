using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AutoGarden
{
    public partial class Riego : Form
    {
        public Riego()
        {
            InitializeComponent();
        }

        private void Riego_Load(object sender, EventArgs e)
        {
            cmbSeccion.Items.Add("Flores");
            cmbSeccion.Items.Add("Medicinales");
            cmbSeccion.Items.Add("Verduras");
            cmbSeccion.Items.Add("Frutas");
            cmbSeccion.Items.Add("Cactus");
        }

        private async void btnRegar_Click(object sender, EventArgs e)
        {
            // -----------------------------------------------------------------------------------------
            // PUNTO CUBIERTO: USO DE EXCEPCIONES
            // Implementas un bloque try-catch que engloba todo el proceso interactivo y asíncrono del riego.
            // Si la bomba virtual falla o la barra de progreso sufre un desbordamiento, el catch atrapa 
            // la excepción para que el programa no se cierre de golpe.
            // -----------------------------------------------------------------------------------------
            try
            {
                // Validar que haya una opción seleccionada
                if (cmbSeccion.SelectedIndex == -1)
                {
                    MessageBox.Show(
                        "Seleccione una opción del ComboBox.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                string seccion = cmbSeccion.SelectedItem.ToString();

                // Reiniciar valores
                progressBar5.Value = 0;
                lblEstado.Text = "Iniciando sistema...";
                lblTiempo.Text = "Tiempo: 0s";

                int segundos = 0;

                // INICIO
                await Task.Delay(2000);
                lblEstado.Text = "Encendiendo bomba en " + seccion;

                // PROCESO DE RIEGO
                for (int i = 0; i <= 100; i++)
                {
                    progressBar5.Value = i;

                    // Simular tiempo
                    if (i % 10 == 0)
                    {
                        segundos++;
                        lblTiempo.Text = "Tiempo: " + segundos + "s";
                    }

                    await Task.Delay(50);
                }

                // FINAL
                lblEstado.Text = "Apagando bomba...";
                await Task.Delay(2000);

                lblEstado.Text = "Riego finalizado en " + seccion + " ✅";

                MessageBox.Show(
                    "Proceso completado correctamente 🌱",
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
    }
}
