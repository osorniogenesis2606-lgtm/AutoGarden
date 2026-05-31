using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AutoGarden
{
    public partial class Captus : Form
    {
        private List<Control> listaControles = new List<Control>();
        public Captus()
        {
            InitializeComponent();
        }

        private void Captus_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Add("Nopal");
            comboBox1.Items.Add("Biznaga");
            comboBox1.Items.Add("Cactus Saguaro");
            comboBox1.Items.Add("Cactus Barril de Oro");
            comboBox1.Items.Add("Cactus Orejas de Conejo");
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string nopal = comboBox1.SelectedItem.ToString();

            switch (nopal)
            {
                case "Nopal":
                    lblInformacion.Text =
                        "Humedad ideal: 30% - 50%\n" +
                        "pH ideal: 6.0 - 7.5\n" +
                        "Temperatura ideal: 20°C - 35°C\n" +
                        "Cuidados especiales: Requiere mucha luz solar y riego escaso.";
                    pictureBox1.Image = Properties.Resources.nopal;
                    break;

                case "Biznaga":
                    lblInformacion.Text =
                        "Humedad ideal: 20% - 40%\n" +
                        "pH ideal: 6.5 - 8.0\n" +
                        "Temperatura ideal: 18°C - 30°C\n" +
                        "Cuidados especiales: Evitar exceso de agua y proporcionar luz directa.";
                    pictureBox1.Image = Properties.Resources.biznaga;
                    break;

                case "Orejas de Conejo":
                    lblInformacion.Text =
                        "Humedad ideal: 25% - 45%\n" +
                        "pH ideal: 6.0 - 7.5\n" +
                        "Temperatura ideal: 18°C - 32°C\n" +
                        "Cuidados especiales: Necesita buen drenaje y exposición solar abundante.";
                    pictureBox1.Image = Properties.Resources.orejadeconejo;
                    break;

                case "Saguaro":
                    lblInformacion.Text =
                        "Humedad ideal: 15% - 35%\n" +
                        "pH ideal: 6.0 - 8.0\n" +
                        "Temperatura ideal: 20°C - 40°C\n" +
                        "Cuidados especiales: Crecimiento lento, requiere mucha luz y poco riego.";
                    pictureBox1.Image = Properties.Resources.saguaro;
                    break;

                case "Barril de Oro":
                    lblInformacion.Text =
                        "Humedad ideal: 20% - 40%\n" +
                        "pH ideal: 6.0 - 7.5\n" +
                        "Temperatura ideal: 18°C - 35°C\n" +
                        "Cuidados especiales: Tolera sequías prolongadas, necesita suelo bien drenado.";
                    pictureBox1.Image = Properties.Resources.barrildeoro;
                    break;

                default:
                    lblInformacion.Text = "Información no disponible.";
                    break;
            }

        }
    }
}
