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
    public partial class Plantasverdes : Form
    {
        private List<Control> listaControles = new List<Control>();
        public Plantasverdes()
        {
            InitializeComponent();
        }

        private void Plantasverdes_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Add("Palmera Areca");
            comboBox1.Items.Add("Monstera");
            comboBox1.Items.Add("Helecho Boston");
            comboBox1.Items.Add("Costilla de Adán");
            comboBox1.Items.Add("Ave del Paraíso");
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string verde = comboBox1.SelectedItem.ToString();

            switch (verde)
            {
                case "Palmera Areca":
                    lblInformacion.Text =
                        "Humedad ideal: 50% - 70%\n" +
                        "pH ideal: 6.0 - 7.0\n" +
                        "Temperatura ideal: 18°C - 27°C\n" +
                        "Cuidados especiales: Necesita luz indirecta brillante y riego moderado.";
                    pictureBox1.Image = Properties.Resources.palmeraareca;
                    break;

                case "Monstera":
                    lblInformacion.Text =
                        "Humedad ideal: 60% - 80%\n" +
                        "pH ideal: 5.5 - 7.0\n" +
                        "Temperatura ideal: 18°C - 30°C\n" +
                        "Cuidados especiales: Prefiere ambientes húmedos y luz indirecta.";
                    pictureBox1.Image = Properties.Resources.mostera;
                    break;

                case "Helecho Boston":
                    lblInformacion.Text =
                        "Humedad ideal: 60% - 80%\n" +
                        "pH ideal: 5.0 - 6.5\n" +
                        "Temperatura ideal: 16°C - 24°C\n" +
                        "Cuidados especiales: Mantener el sustrato húmedo y evitar el sol directo.";
                    pictureBox1.Image = Properties.Resources.helechoboston;
                    break;

                case "Costilla de Adán":
                    lblInformacion.Text =
                        "Humedad ideal: 60% - 80%\n" +
                        "pH ideal: 5.5 - 7.0\n" +
                        "Temperatura ideal: 18°C - 30°C\n" +
                        "Cuidados especiales: Requiere luz indirecta y riego moderado.";
                    pictureBox1.Image = Properties.Resources.costilladeadan;
                    break;

                case "Ave del Paraíso":
                    lblInformacion.Text =
                        "Humedad ideal: 50% - 70%\n" +
                        "pH ideal: 6.0 - 7.5\n" +
                        "Temperatura ideal: 18°C - 30°C\n" +
                        "Cuidados especiales: Necesita buena iluminación y riego regular.";
                    pictureBox1.Image = Properties.Resources.avedelparaiso;
                    break;

                default:
                    lblInformacion.Text = "Información no disponible.";
                    break;
            }
        }
    }
}
