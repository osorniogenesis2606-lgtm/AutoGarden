using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AutoGarden
{
    public partial class Verdura : Form
    {
        private List<Control> listaControles = new List<Control>();
        public Verdura()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Verdura_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Add("Lechuga");
            comboBox1.Items.Add("Zanahoria");
            comboBox1.Items.Add("Brocoli");
            comboBox1.Items.Add("Pepino");
            comboBox1.Items.Add("Tomate");

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

            string verdura = comboBox1.SelectedItem.ToString();
            switch (verdura)
            {
                case "Lechuga":
                    lblInformacion.Text =
                        "Humedad ideal: 60% - 80%\n" +
                        "pH ideal: 6.0 - 7.0\n" +
                        "Temperatura ideal: 15°C - 20°C\n" +
                        "Cuidados especiales: Requiere riego frecuente y clima fresco.";
                    pictureBox1.Image = Properties.Resources.lechuga;
                    break;

                case "Zanahoria":
                    lblInformacion.Text =
                        "Humedad ideal: 50% - 70%\n" +
                        "pH ideal: 6.0 - 6.8\n" +
                        "Temperatura ideal: 16°C - 24°C\n" +
                        "Cuidados especiales: Necesita suelo suelto y profundo.";
                    pictureBox1.Image = Properties.Resources.zanahoria;
                    break;

                case "Brocoli":
                    lblInformacion.Text =
                        "Humedad ideal: 60% - 75%\n" +
                        "pH ideal: 6.0 - 7.0\n" +
                        "Temperatura ideal: 18°C - 24°C\n" +
                        "Cuidados especiales: Sensible al calor excesivo.";
                    pictureBox1.Image = Properties.Resources.brocoli;
                    break;

                case "Pepino":
                    lblInformacion.Text =
                        "Humedad ideal: 70% - 85%\n" +
                        "pH ideal: 5.5 - 7.0\n" +
                        "Temperatura ideal: 20°C - 30°C\n" +
                        "Cuidados especiales: Requiere abundante agua y soporte.";
                    pictureBox1.Image = Properties.Resources.pepino;
                    break;

                case "Tomate":
                    lblInformacion.Text =
                        "Humedad ideal: 60% - 80%\n" +
                        "pH ideal: 6.0 - 6.8\n" +
                        "Temperatura ideal: 20°C - 28°C\n" +
                        "Cuidados especiales: Necesita mucha luz solar y poda.";
                    pictureBox1.Image = Properties.Resources.tomate;
                    break;

                default:
                    lblInformacion.Text = "Información no disponible.";
                    pictureBox1.Image = null;
                    break;
            }
        }
    }
}
