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
    public partial class Medicinal : Form
    {
        private List<Control> listaControles = new List<Control>();
        public Medicinal()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string medicina = comboBox1.SelectedItem.ToString();

            switch (medicina) 
            {
                case "Manzanilla": lblInformacion.Text = "Humedad ideal: 50% - 70%\n" +
                        "pH ideal: 5.6 - 7.5\n" + "Temperatura ideal: 15°C - 25°C\n" +
                        "Cuidados especiales: Necesita buena luz solar y riego moderado.";
                    pictureBox1.Image = Properties.Resources.manzanilla; 
                    break;

                case "Menta": lblInformacion.Text = "Humedad ideal: 60% - 80%\n" +
                        "pH ideal: 6.0 - 7.0\n" + "Temperatura ideal: 18°C - 28°C\n" +
                        "Cuidados especiales: Requiere suelo húmedo constantemente."; 
                    pictureBox1.Image = Properties.Resources.menta;
                    break;

                case "Aloe Vera": lblInformacion.Text = "Humedad ideal: 30% - 50%\n" +
                        "pH ideal: 6.0 - 8.0\n" + "Temperatura ideal: 20°C - 30°C\n" +
                        "Cuidados especiales: Evitar exceso de agua y necesita bastante sol.";
                    pictureBox1.Image = Properties.Resources.aloevera;
                    break;

                case "Lavanda": lblInformacion.Text = "Humedad ideal: 40% - 60%\n" + 
                        "pH ideal: 6.5 - 7.5\n" + "Temperatura ideal: 15°C - 30°C\n" +
                        "Cuidados especiales: Necesita excelente drenaje y mucha luz solar.";
                    pictureBox1.Image = Properties.Resources.lavanda;
                    break;

                case "Romero": lblInformacion.Text = "Humedad ideal: 40% - 60%\n" + 
                        "pH ideal: 6.0 - 7.5\n" + "Temperatura ideal: 18°C - 32°C\n" + 
                        "Cuidados especiales: Requiere poca agua y bastante sol.";
                    pictureBox1.Image = Properties.Resources.romero;
                    break; 

                default: lblInformacion.Text = "Información no disponible."; 
                    pictureBox1.Image = null; break; }
        }

        private void Medicinal_Load(object sender, EventArgs e)
        {
            comboBox1.Items.Add("Manzanilla");
            comboBox1.Items.Add("Menta");
            comboBox1.Items.Add("Aloe Vera");
            comboBox1.Items.Add("Lavanda");
            comboBox1.Items.Add("Romero");
        }
    }
}
