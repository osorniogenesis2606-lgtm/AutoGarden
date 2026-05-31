using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AutoGarden
{
    public partial class Ornamental : Form
    {
        private List<Control> listaControles = new List<Control>();
        public Ornamental()
        {
            InitializeComponent();
        }

        private void Ornamental_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Add("Rosa");
            comboBox1.Items.Add("Orquidea");
            comboBox1.Items.Add("Lirio");
            comboBox1.Items.Add("Hibisco");
            comboBox1.Items.Add("Dalia");
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string flor = comboBox1.SelectedItem.ToString();

            switch (flor)
            { 
            case "Rosa":
                lblInformacion.Text =
                    "Humedad ideal: 50% - 70%\n" +
                    "pH ideal: 6.0 - 6.5\n" +
                    "Temperatura ideal: 15°C - 26°C\n" +
                    "Cuidados especiales: Necesita mucha luz solar y poda frecuente.";
                pictureBox1.Image = Properties.Resources.rosa;
                break;

            case "Orquidea":
                lblInformacion.Text =
                    "Humedad ideal: 60% - 80%\n" +
                    "pH ideal: 5.5 - 6.5\n" +
                    "Temperatura ideal: 18°C - 28°C\n" +
                    "Cuidados especiales: Requiere humedad alta y luz indirecta.";
                pictureBox1.Image = Properties.Resources.orquidea;
                break;

            case "Lirio":
                lblInformacion.Text =
                    "Humedad ideal: 50% - 70%\n" +
                    "pH ideal: 6.0 - 7.0\n" +
                    "Temperatura ideal: 16°C - 24°C\n" +
                    "Cuidados especiales: Necesita suelo bien drenado.";
                pictureBox1.Image = Properties.Resources.lirio;
                break;

            case "Hibisco":
                lblInformacion.Text =
                    "Humedad ideal: 60% - 80%\n" +
                    "pH ideal: 6.0 - 6.8\n" +
                    "Temperatura ideal: 20°C - 32°C\n" +
                    "Cuidados especiales: Requiere abundante agua y mucho sol.";
                pictureBox1.Image = Properties.Resources.hibisco;
                break;

            case "Dalia":
                lblInformacion.Text =
                    "Humedad ideal: 55% - 75%\n" +
                    "pH ideal: 6.2 - 7.0\n" +
                    "Temperatura ideal: 18°C - 26°C\n" +
                    "Cuidados especiales: Necesita riego moderado y protección contra heladas.";
                pictureBox1.Image = Properties.Resources.dalia;
                break;

            default:
                lblInformacion.Text = "Información no disponible.";
                pictureBox1.Image = null;
                break;
            }
        }
    }
}
